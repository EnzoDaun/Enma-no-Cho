using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O atirador (design, seção 6): mantém a distância média, brilha e lança a bola de fogo em linha reta; se o ninja
    // chega perto, recua antes de atirar de novo. O que fazer a cada momento é do RangedTactic; o brilho, o tiro e a
    // espera até o próximo, do WindupCycle.
    public class ShooterBrain : EnemyBrain
    {
        // A bola de fogo do conjunto de arte, pelo Projectile com o pool (design, seção 8).
        [SerializeField] Sprite[] fireballFrames;
        [SerializeField] float fireballFrameTime = 0.08f;
        // Meio tile: a bola desenhada tem 16 px, e um corpo menor que o desenho passaria raspando sem acertar.
        [SerializeField] float fireballRadius = 0.25f;

        WindupCycle cycle;
        int playerMask;
        int wallMask;
        bool alert;
        Vector2 velocity;
        Vector2 aim;

        protected override Vector2 DesiredVelocity => velocity;

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
                return;
            cycle = new WindupCycle(stats.windupDuration, stats.recoverDuration);
            // A camada que o tiro acerta é de quem atira: a bola de fogo não acerta os outros inimigos.
            playerMask = LayerMask.GetMask("Player");
            wallMask = LayerMask.GetMask("Wall");
        }

        protected override void Think(float now, Vector2 toTarget)
        {
            // Parado até o ninja chegar perto, como o monge.
            alert |= toTarget.magnitude <= stats.detectRange;
            velocity = Vector2.zero;
            if (cycle.TryStrike(now))
                Fire();
            else if (alert && !cycle.InWindup(now))
            {
                // O lançamento só sai quando o recuo está em jogo: longe do ninja, a parede atrás não importa.
                float distance = toTarget.magnitude;
                bool blocked = distance < stats.retreatRange && BlockedToward(-toTarget, stats.retreatClearance);
                switch (RangedTactic.Decide(distance, CanSee(toTarget), stats.retreatRange, stats.attackRange, blocked))
                {
                    case RangedMove.Approach:
                        velocity = ChaseDirection(now) * stats.moveSpeed;
                        break;
                    // shortcut: recua em linha reta, e a parede o segura; trocar pela grade se ele travar nos cantos das salas do MU-02.
                    case RangedMove.Retreat:
                        velocity = -toTarget.normalized * stats.moveSpeed;
                        break;
                    case RangedMove.Shoot:
                        // A mira trava no começo do brilho: o ninja que se mexer durante o aviso escapa.
                        if (!cycle.Busy(now))
                        {
                            aim = toTarget.normalized;
                            cycle.Begin(now);
                        }
                        break;
                }
            }

            // O brilho é o aviso do tiro (design, seção 6): clarões brancos enquanto ele carrega; sem HitFeedback, a cor.
            bool lit = cycle.Lit(now, blinkInterval);
            if (feedback != null)
                feedback.Glow(body, lit);
            else
                body.color = lit ? windupTint : Color.white;
            var look = cycle.InWindup(now) ? aim : toTarget;
            facing = Facing.FromVector(look.x, look.y, facing);
            Play(CharacterAnimation.State(velocity != Vector2.zero ? CharacterAction.Walk : CharacterAction.Idle, facing));
        }

        // Levar golpe acorda o atirador, mesmo de longe.
        protected override void OnHurt() => alert = true;

        void Fire()
        {
            var shot = new Projectile.Shot
            {
                Frames = fireballFrames,
                FrameTime = fireballFrameTime,
                Speed = stats.projectileSpeed,
                Damage = stats.damage,
                Knockback = 1f,
                Targets = playerMask,
                Radius = fireballRadius,
            };
            // Do meio do corpo, e não dos pés. Encostado na parede, o meio do corpo fica dentro dela, e a bola sumiria no
            // quadro em que nasce (medido no IN-07: na parede de cima, o centro fica 0,54 dentro do colisor); aí ela sai
            // dos pés, um raio à frente na mira.
            Vector2 from = body.bounds.center;
            if (Physics2D.OverlapCircle(from, fireballRadius, wallMask) != null)
                from = (Vector2)transform.position + aim * fireballRadius;
            Projectile.Fire(shot, from, aim);
            if (feedback != null)
                feedback.Play(Sfx.Swing);
        }
    }
}
