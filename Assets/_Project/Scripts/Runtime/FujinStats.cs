using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais das seções 5 e 6 do design (e os que elas não fixam); o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Fujin Stats")]
    public class FujinStats : ScriptableObject
    {
        // O nome na barra do chefe (design, seção 4).
        public string displayName = "Fujin do Portão";

        [Header("Vida e movimento")]
        public int maxHealth = 30;
        // Flutua devagar para ficar a esta distância do ninja: perto, as lâminas não abrem; longe, a rajada não alcança.
        public float moveSpeed = 1.2f;
        public float minDistance = 3f;
        public float maxDistance = 5f;
        // Flutuando entre um golpe e o outro: o tempo de o ninja chegar perto e bater.
        public float betweenAttacks = 1f;

        [Header("Rajada")]
        public float gustWarning = 0.8f;
        public float gustDuration = 1.5f;
        public float gustRecover = 1.5f;
        // Duas vezes o corpo do ninja: sair pelo lado pede um passo de verdade.
        public float gustWidth = 3f;
        // Abaixo do andar do ninja (5): parado, ele anda ~6 unidades em 1,5 s; andando contra, avança devagar. Mais forte
        // que o andar vira a sucção que a seção 6 descarta.
        public float windSpeed = 4f;

        [Header("Redemoinhos")]
        public int whirlwindMin = 2;
        public int whirlwindMax = 3;
        // O mesmo tempo dos outros círculos no chão.
        public float whirlwindWarning = 0.8f;
        // O funil de 32 px tem ~1 unidade de largura embaixo.
        public float whirlwindRadius = 0.45f;
        // Devagar perto do andar do ninja (5): dá para manter distância, e o perigo é a rajada empurrar para eles.
        public float whirlwindSpeed = 1.5f;
        public float whirlwindLifetime = 8f;
        // Nunca surge em cima do ninja: o círculo é aviso, e não golpe.
        public float whirlwindMinDistance = 3f;
        public int whirlwindDamage = 1;
        public float whirlwindRecover = 0.8f;

        // O mesmo leque do Oni (CH-04), com 3 linhas: os 30° e o raio vêm da medida de lá.
        [Header("Lâminas de vento")]
        public int bladeLines = 3;
        public float bladeSpacing = 30f;
        public float bladeWindup = 0.6f;
        public float bladeSpeed = 6f;
        public int bladeDamage = 1;
        public float bladeRadius = 0.3f;
        public float bladeRecover = 0.8f;
    }
}
