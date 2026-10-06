using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais da seção 5 do design; o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Player Stats")]
    public class PlayerStats : ScriptableObject
    {
        [Header("Vida")]
        public int maxHealth = 5;
        public float hurtInvulnerability = 1f;

        [Header("Movimento")]
        public float moveSpeed = 5f;
        public float dashSpeed = 15f;
        public float dashDuration = 0.15f;
        public float dashCooldown = 0.6f;

        [Header("Ataque")]
        public int damage = 1;
        public int comboSteps = 3;
        public float comboWindow = 0.5f;
        public float attackCooldown = 0.25f;
        public float slashRadius = 1.2f;
        public float slashAngle = 120f;
        // O 3º golpe do combo: efeito e alcance maiores (design, seção 4).
        public float finisherScale = 1.5f;

        [Header("Onigiri (design, seção 5)")]
        public int onigiriCount = 2;
        public int onigiriHeal = 2;
        // Parado comendo: é o risco que faz curar no meio da luta ser uma escolha.
        public float eatDuration = 0.6f;

        [Header("Impacto (design, seção 5)")]
        public float hitstopDuration = 0.02f;
        public float shakeDuration = 0.1f;
        // 0,125 unidade = 2 px a PPU 16: menos que 1 px some no grid da Pixel Perfect Camera.
        public float shakeStrength = 0.125f;
    }
}
