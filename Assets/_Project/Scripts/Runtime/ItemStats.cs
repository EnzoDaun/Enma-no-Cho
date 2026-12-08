using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Um equipável ou um amuleto (design, seções 4 e 5): o asset é o dono do que ele soma, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Item Stats")]
    public class ItemStats : ScriptableObject
    {
        public string displayName = "Bandana";
        // O amuleto soma para sempre, sem ocupar espaço; o equipável ocupa um dos dois espaços.
        public bool amulet;

        [Header("O que soma (negativo tira, como a Velocidade da Máscara de Oni)")]
        public int health;
        public int ki;
        public int strength;
        public int speed;

        [Header("Desenho")]
        // O ícone inteiro, no espaço de 32 do HUD; o amuleto não tem espaço e aparece nos corações e no Ki.
        public Sprite icon;
        // No chão, só o desenho do ícone, sem o fundo: o ícone inteiro parecia um botão no meio da sala.
        public Sprite groundSprite;

        public AttributeBonus Bonus => new AttributeBonus(health, ki, strength, speed);

        // O que a pausa, o chão e o aviso de pegar mostram: "Bandana: Força +1" (design, seção 4).
        public string Description => displayName + ": " + ItemDescription.Effect(Bonus);
    }
}
