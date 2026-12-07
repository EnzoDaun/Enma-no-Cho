using Game.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Runtime
{
    // Uma arma (design, seções 4 e 5): o asset é o dono dos números e do jeito dela, ajuste jogando.
    // O que vale para todas as armas (janela do combo, tamanho do golpe final) fica no PlayerStats.
    // Com o mesmo efeito, o mesmo som e o mesmo ritmo, as três pareciam uma arma só (conferência da Tarefa 25).
    [CreateAssetMenu(menuName = "Enma/Weapon Stats")]
    public class WeaponStats : ScriptableObject
    {
        public string displayName = "Katana";
        public int damage = 1;
        // O último golpe do combo é o maior; trocar de arma recria o combo com este tamanho.
        public int comboSteps = 3;
        public float attackCooldown = 0.25f;

        [Header("Área")]
        // Arco: raio e abertura. Faixa (a lança): comprimento = alcance, largura abaixo; o arco não conta.
        public float slashRadius = 1.2f;
        public float slashAngle = 120f;
        public bool strip;
        public float stripWidth = 0.5f;

        [Header("Ritmo")]
        // Vezes o empurrão normal do inimigo: o sai empurra pouco para o inimigo continuar ao alcance.
        public float knockback = 1f;
        // Passo à frente a cada golpe, em unidades (a estocada da lança).
        public float stepForward;
        // Fração da velocidade de andar enquanto o golpe dura: 0 para, 1 anda normal.
        public float moveWhileAttacking = 0.6f;

        [Header("Último golpe próprio (o giro da lança, a foice da kusarigama)")]
        // Ligado, o último golpe do combo tem área e dano próprios, em vez do golpe 1,5 vez maior, e é parado, sem o
        // passo à frente (design, seções 4 e 5). Os nomes antigos são do giro, que foi o primeiro: sem eles a
        // Lance.asset perderia o giro sem aviso.
        [FormerlySerializedAs("finisherSpin")] public bool ownFinisher;
        [FormerlySerializedAs("spinRadius")] public float finisherReach = 1.5f;
        // 360 é o giro em volta toda; menos, um arco para a mira, desenhado afastado como o golpe normal.
        public float finisherAngle = 360f;
        [FormerlySerializedAs("spinDamage")] public int finisherDamage = 1;
        // Vezes o empurrão normal: o giro joga quem chegou perto para a distância da estocada.
        [FormerlySerializedAs("spinKnockback")] public float finisherKnockback = 2f;
        // O CircularSlash desenha ~0,94 de raio; este fator faz o desenho cobrir o alcance do giro.
        [FormerlySerializedAs("spinEffectScale")] public float finisherEffectScale = 1.5f;

        [Header("Efeito e som")]
        public Sprite[] effectFrames;
        public Sprite[] finisherFrames;
        // Giro do desenho em graus, para ele apontar para a mira (o Cut é diagonal na folha).
        public float effectAngle;
        // Tamanho do desenho do golpe normal: a ōdachi corta "maior" com o mesmo SlashCurved da katana.
        public float effectScale = 1f;
        // Ligado, o golpe normal é a corrente da kusarigama: um traço desenhado pelo jogo até o alcance, na faixa da
        // estocada, sem quadros de efeito (design, seção 4).
        public bool chain;
        // Distância do efeito à frente do ninja, para a estocada aparecer onde acerta.
        public float effectForward;
        // Os cortes em arco alternam o lado a cada passo; a estocada, espelhada, sairia torta.
        public bool alternateSides = true;
        public AudioClip swingSound;

        [Header("Desenho")]
        // A arma no chão, quando sai do baú ou fica para trás na troca.
        public Sprite groundSprite;
        // A arma na mão enquanto o golpe dura, com a lâmina para baixo na folha.
        public Sprite inHandSprite;

        // As quatro notas saem dos números acima, nunca gravadas à parte (design, seção 4).
        public WeaponScores Scores => ScoresFor(damage);

        // As notas com o dano já forjado: a nota de Dano conta o ferreiro (design, seção 4).
        public WeaponScores ScoresFor(int forgedDamage) => WeaponRating.Rate(forgedDamage, slashRadius, attackCooldown, strip, slashAngle);
    }
}
