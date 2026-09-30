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
    }
}
