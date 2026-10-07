using UnityEngine;

namespace Game.Runtime
{
    // Uma arma (design, seções 4 e 5): o asset é o dono dos números dela, ajuste jogando.
    // O que vale para todas as armas (janela do combo, tamanho do golpe final) fica no PlayerStats.
    [CreateAssetMenu(menuName = "Enma/Weapon Stats")]
    public class WeaponStats : ScriptableObject
    {
        public string displayName = "Katana";
        public int damage = 1;
        // O último golpe do combo é o maior; trocar de arma recria o combo com este tamanho.
        public int comboSteps = 3;
        public float slashRadius = 1.2f;
        public float slashAngle = 120f;
        public float attackCooldown = 0.25f;
        // O desenho da arma no chão, quando sai do baú ou fica para trás na troca.
        public Sprite groundSprite;
    }
}
