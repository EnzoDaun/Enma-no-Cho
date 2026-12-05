using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O lutador: Idle → Chase → Windup → Attack → Recover → Chase (design, seção 6). A navegação, a vida, o empurrão
    // e a morte são do EnemyBrain.
    public class MonkBrain : EnemyBrain
    {
        enum State { Idle, Chase, Windup, Recover }

        [SerializeField] SlashArc slash;
        // O aviso é o arco do golpe no chão, na cor dos avisos (design, seção 6).
        [SerializeField] GroundMark warning;
        // O golpe levanta fumaça no arco.
        [SerializeField] Sprite[] smokeFrames;
        [SerializeField] float smokeFrameTime = 0.08f;
        [SerializeField] float smokeScale = 0.75f;

        State state;
        float stateEndsAt;
        Vector2 chaseDirection;
        Vector2 attackDirection;

        protected override bool HasDeathAnimation => true;

        protected override Vector2 DesiredVelocity => state == State.Chase ? chaseDirection * stats.moveSpeed : Vector2.zero;

        protected override void Think(float now, Vector2 toTarget)
        {
            body.color = state == State.Windup && Mathf.Repeat(now, blinkInterval * 2f) < blinkInterval ? windupTint : Color.white;

            switch (state)
            {
                case State.Idle:
                    if (toTarget.magnitude <= stats.detectRange)
                        state = State.Chase;
                    break;

                case State.Chase:
                    chaseDirection = ChaseDirection(now);
                    if (toTarget.magnitude <= stats.attackRange)
                    {
                        // A direção trava aqui: o aviso mostra onde o golpe vai cair.
                        attackDirection = toTarget.normalized;
                        warning.ShowSector(slash.transform.position, attackDirection, stats.slashRadius, stats.slashAngle, stats.windupDuration);
                        Enter(State.Windup, stats.windupDuration);
                    }
                    break;

                case State.Windup:
                    if (now >= stateEndsAt)
                    {
                        // Attack dura um quadro: o golpe acerta na hora e o Recover segura a pose de ataque.
                        warning.Hide();
                        slash.Swing(attackDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                        RaiseSmoke();
                        if (feedback != null)
                            feedback.Play(Sfx.Swing);
                        Enter(State.Recover, stats.recoverDuration);
                    }
                    break;

                case State.Recover:
                    if (now >= stateEndsAt)
                        state = State.Chase;
                    break;
            }

            // Do aviso ao fim do golpe o monge olha para onde vai bater, mesmo que o ninja já tenha saído dali.
            bool attacking = state == State.Windup || state == State.Recover;
            var look = attacking ? attackDirection : toTarget;
            facing = Facing.FromVector(look.x, look.y, facing);
            var action = state == State.Recover ? CharacterAction.Attack
                : state == State.Chase ? CharacterAction.Walk
                : CharacterAction.Idle;
            Play(CharacterAnimation.State(action, facing));
        }

        // Golpe não interrompe o ataque do monge: parado, ele passa a perseguir quem bateu.
        protected override void OnHurt()
        {
            if (state == State.Idle)
                state = State.Chase;
        }

        protected override void OnDeath()
        {
            warning.Hide();
            slash.gameObject.SetActive(false);
        }

        // Três nuvens no arco, nas pontas e no meio, a dois terços do alcance: a poeira mostra onde o golpe pegou.
        void RaiseSmoke()
        {
            if (smokeFrames == null || smokeFrames.Length == 0)
                return;
            float baseAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            for (int i = -1; i <= 1; i++)
            {
                float a = (baseAngle + i * stats.slashAngle / 3f) * Mathf.Deg2Rad;
                var at = (Vector2)slash.transform.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * stats.slashRadius * 0.66f;
                FxSprite.Play(smokeFrames, smokeFrameTime, at, smokeScale);
            }
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }
    }
}
