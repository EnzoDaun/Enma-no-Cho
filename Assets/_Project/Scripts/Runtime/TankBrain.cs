using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O tanque (design, seção 6): lento, não é empurrado pelos golpes; pisca com o contorno de um arco largo no chão à
    // frente e acerta o arco. A janela para atacar é depois do golpe, parado na recuperação. Quando golpear e o piscar
    // são do WindupCycle; não ser empurrado é o empurrão zerado no asset.
    public class TankBrain : EnemyBrain
    {
        [SerializeField] SlashArc slash;
        // O aviso é o arco do golpe no chão, na cor dos avisos (design, seção 6).
        [SerializeField] GroundMark warning;

        WindupCycle cycle;
        bool alert;
        Vector2 velocity;
        Vector2 attackDirection;

        protected override Vector2 DesiredVelocity => velocity;

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
                return;
            cycle = new WindupCycle(stats.windupDuration, stats.recoverDuration);
        }

        protected override void Think(float now, Vector2 toTarget)
        {
            alert |= toTarget.magnitude <= stats.detectRange;
            velocity = Vector2.zero;
            if (cycle.TryStrike(now))
            {
                warning.Hide();
                slash.Swing(attackDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                if (feedback != null)
                    feedback.Play(Sfx.Swing);
            }
            else if (alert && !cycle.Busy(now))
            {
                if (cycle.TryBegin(now, toTarget.magnitude, stats.attackRange))
                {
                    // A direção trava aqui: o aviso mostra onde o golpe vai cair.
                    attackDirection = toTarget.normalized;
                    warning.ShowSector(slash.transform.position, attackDirection, stats.slashRadius, stats.slashAngle, stats.windupDuration);
                }
                else
                    velocity = ChaseDirection(now) * stats.moveSpeed;
            }

            body.color = cycle.Lit(now, blinkInterval) ? windupTint : Color.white;
            // Do aviso ao fim da recuperação ele olha para onde bateu, mesmo que o ninja já tenha saído dali.
            var look = cycle.Busy(now) ? attackDirection : toTarget;
            facing = Facing.FromVector(look.x, look.y, facing);
            Play(CharacterAnimation.State(velocity != Vector2.zero ? CharacterAction.Walk : CharacterAction.Idle, facing));
        }

        protected override void OnHurt() => alert = true;

        protected override void OnDeath()
        {
            warning.Hide();
            slash.gameObject.SetActive(false);
        }
    }
}
