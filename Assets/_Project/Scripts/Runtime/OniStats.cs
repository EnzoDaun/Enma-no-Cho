using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais da seção 6 do design (e os que ela não fixa); o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Oni Stats")]
    public class OniStats : ScriptableObject
    {
        // O nome na barra do chefe (design, seção 4).
        public string displayName = "Oni do Sanzu";

        [Header("Vida e fases")]
        public int maxHealth = 40;
        public float phaseTwoThreshold = 0.5f;
        public float phaseTwoSpeedMultiplier = 1.25f;
        // A virada (design, seções 5 e 6): parado e sem levar golpe, com a explosão que afasta o ninja.
        public float phaseTwoTransition = 1.2f;
        public float phaseTwoPush = 3f;
        // Na segunda fase os avisos duram esta fração do normal.
        public float phaseTwoWarningScale = 0.8f;
        // Na pancada dupla, o segundo anel sai este tempo depois do primeiro: mais que a recarga do dash.
        public float doubleSlamDelay = 0.8f;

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

        // Só na segunda fase, no lugar da investida quando a recarga acabou (design, seção 6). O aviso já é o
        // tempo da segunda fase: o leque não existe na primeira, e não leva a redução dos outros avisos.
        [Header("Leque de fogo")]
        public int fanLines = 5;
        // O corpo do ninja tem 1,5 de altura: com 30°, o vão entre as bordas de duas linhas já passa disso a ~4
        // unidades, a distância mínima do leque. Com 20°, a 5 unidades ele tinha 1,1, e o ninja não cabia (medido no
        // CH-04). Perto do Oni o vão fecha, e a saída é o dash.
        public float fanSpacing = 30f;
        public float fanWindup = 0.6f;
        // Mais lento que o shuriken (10), para dar para ler as linhas e sair delas.
        public float fanSpeed = 6f;
        public int fanDamage = 1;
        // O raio do tiro é meia largura da linha marcada: o aviso mostra exatamente o que machuca.
        public float fanRadius = 0.3f;
        public float fanRecover = 0.8f;
        public float fanCooldown = 4f;
    }
}
