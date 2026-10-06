using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais da seção 6 do design (e os que ela não fixa); o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Oni Stats")]
    public class OniStats : ScriptableObject
    {
        [Header("Vida e fases")]
        public int maxHealth = 40;
        public float phaseTwoThreshold = 0.5f;
        public float phaseTwoSpeedMultiplier = 1.25f;

        [Header("Movimento")]
        public float moveSpeed = 1.5f;

        [Header("Corte")]
        public int damage = 1;
        public float slashRange = 2.5f;
        public float slashRadius = 2.2f;
        public float slashAngle = 150f;
        public float slashWindup = 0.5f;
        public float slashRecover = 0.8f;

        [Header("Investida")]
        public float chargeMinDistance = 4f;
        public float chargeWarning = 0.8f;
        public float chargeSpeedMultiplier = 2.5f;
        // Trava de segurança: se a investida não bater em nada, ela acaba sozinha.
        public float chargeMaxDuration = 1.5f;
        public float stunDuration = 1.5f;

        [Header("Pancada no chão")]
        public float slamWindup = 0.6f;
        public float slamRecover = 0.8f;
        public float slamCooldown = 4f;
        public float ringSpeed = 5f;
        public float ringMaxRadius = 10f;
        public float ringThickness = 0.5f;
    }
}
