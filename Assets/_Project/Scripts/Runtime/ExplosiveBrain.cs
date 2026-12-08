using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O explosivo (design, seção 6), o que pede o dash: vem flutuando até o ninja, para, pisca com o círculo no chão e
    // explode. Quando começa e o piscar são do WindupCycle; o círculo e o dano dentro dele, do CircleStrike. O raio
    // do círculo é o slashRadius do asset.
    public class ExplosiveBrain : EnemyBrain
    {
        [SerializeField] CircleStrike explosion;

        WindupCycle cycle;
        bool alert;
        Vector2 velocity;

        protected override Vector2 DesiredVelocity => velocity;

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
                return;
            cycle = new WindupCycle(stats.windupDuration, 0f);
        }

        protected override void Think(float now, Vector2 toTarget)
        {
            alert |= toTarget.magnitude <= stats.detectRange;
            velocity = Vector2.zero;
            if (cycle.TryStrike(now))
            {
                explosion.Strike(stats.damage);
                // A explosão é a morte dele, pelo mesmo caminho do golpe do ninja: a porta da sala conta e a moeda cai.
                TakeDamage(health.Current, Vector2.zero);
                return;
            }
            if (alert && !cycle.Busy(now))
            {
                if (cycle.TryBegin(now, toTarget.magnitude, stats.attackRange))
                    explosion.Show(transform.position, stats.slashRadius, stats.windupDuration);
                else
                    velocity = ChaseDirection(now) * stats.moveSpeed;
            }

            body.color = cycle.Lit(now, blinkInterval) ? windupTint : Color.white;
            facing = Facing.FromVector(toTarget.x, toTarget.y, facing);
            Play(CharacterAnimation.State(velocity != Vector2.zero ? CharacterAction.Walk : CharacterAction.Idle, facing));
        }

        protected override void OnHurt() => alert = true;

        // Morto pelo ninja antes de explodir, não explode.
        protected override void OnDeath() => explosion.Hide();
    }
}
