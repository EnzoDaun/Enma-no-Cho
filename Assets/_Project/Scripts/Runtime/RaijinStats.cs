using UnityEngine;

namespace Game.Runtime
{
    // Valores iniciais das seções 5 e 6 do design (e os que elas não fixam); o asset é o dono dos números, ajuste jogando.
    [CreateAssetMenu(menuName = "Enma/Raijin Stats")]
    public class RaijinStats : ScriptableObject
    {
        // O nome na barra do chefe (design, seção 4).
        public string displayName = "Raijin do Cume";

        [Header("Vida e movimento")]
        public int maxHealth = 35;
        // Flutua devagar a meia distância do ninja, como o Fujin.
        public float moveSpeed = 1.2f;
        public float minDistance = 3f;
        public float maxDistance = 5f;
        public float betweenAttacks = 1f;
        // Cada golpe tira 1 (seção 6): ele pune pela pressão, e não pelo dano.
        public int damage = 1;
        // O círculo do raio é o mesmo do Raiton (seção 5), que usa o círculo e o raio do Raijin.
        public float circleRadius = 1f;

        [Header("Raios marcados")]
        public int markedCount = 3;
        public float markedWarning = 0.8f;
        // Os de volta a 2,2 do ninja: o vão entre as bordas é de 0,2, e a saída é para longe (a 5 u/s em 0,8 s).
        public float markedDistance = 2.2f;
        public float markedRecover = 0.8f;

        // Como o anel da pancada do Oni (seção 6): a mesma velocidade, o mesmo alcance e a mesma largura.
        [Header("Anel de trovão")]
        public float ringWindup = 0.6f;
        public int ringCount = 3;
        // Mais que a recarga do dash (0,6), como na pancada dupla: dá para atravessar cada anel.
        public float ringInterval = 0.8f;
        public float ringSpeed = 5f;
        public float ringMaxRadius = 10f;
        public float ringThickness = 0.5f;
        public float ringRecover = 0.8f;

        [Header("Linha de raios")]
        public int lineCount = 6;
        public float lineInterval = 0.15f;
        public float lineWarning = 0.8f;
        public float lineRecover = 1.5f;

        [Header("Segunda fase")]
        [Range(0f, 1f)] public float phaseTwoThreshold = 0.5f;
        // O rugido: parado e sem levar golpe, o aviso de que o ritmo vai mudar.
        public float transitionDuration = 1.2f;
        // O enchimento dos círculos e a preparação do anel; o intervalo entre os anéis não muda, é a folga do dash.
        [Range(0.1f, 1f)] public float phaseTwoWarningScale = 0.8f;
        public int phaseTwoExtraCircles = 1;
    }
}
