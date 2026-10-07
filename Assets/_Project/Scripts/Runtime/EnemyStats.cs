using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais das seções 5 e 6 do design; o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Enemy Stats")]
    public class EnemyStats : ScriptableObject
    {
        public int maxHealth = 3;
        public float moveSpeed = 2.5f;
        public float detectRange = 6f;
        public float attackRange = 1f;
        // De quanto em quanto tempo o caminho pela grade é refeito quando o ninja some da vista (design, seção 5).
        public float repathInterval = 0.25f;

        [Header("Golpe")]
        public int damage = 1;
        public float windupDuration = 0.4f;
        public float recoverDuration = 0.6f;
        public float slashRadius = 1.2f;
        public float slashAngle = 120f;

        // Moedas que caem ao morrer, sempre (design, seção 5): sorte não dá para planejar.
        public int coins = 1;

        [Header("Ao ser acertado (design, seção 5)")]
        public float knockbackDuration = 0.1f;
        public float knockbackSpeed = 6f;
    }
}
