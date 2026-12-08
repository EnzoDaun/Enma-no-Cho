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

        // A Vida e o Ki de partida são o maxHealth e o kiCharges.
        [Header("Atributos de partida (design, seções 4 e 5)")]
        public int strength = 0;
        public int speed = 0;
        // Quanto cada ponto de Velocidade soma ao andar; o dash fica igual, porque a esquiva dos chefes foi ajustada nele.
        public float speedPerPoint = 0.05f;

        // Dano, golpes, alcance, arco e recarga são de cada arma (WeaponStats); aqui fica o que vale para todas.
        [Header("Ataque")]
        public float comboWindow = 0.5f;
        // O último golpe do combo da arma: efeito, alcance e empurrão maiores (design, seção 4).
        public float finisherScale = 1.5f;
        // Quanto dura o passo à frente da estocada; o tamanho do passo é da arma.
        public float stepDuration = 0.1f;
        // A arma na mão fica a esta distância da origem do golpe, na direção da mira.
        public float handDistance = 0.35f;

        [Header("Empurrão sem dano (design, seção 6)")]
        // Quanto dura o empurrão da virada do Oni; a distância vem de quem empurra.
        public float shoveDuration = 0.25f;

        [Header("Interagir (design, seção 5)")]
        // Distância do ninja até o baú, a arma no chão, o ferreiro ou o santuário para o E valer.
        public float interactRange = 1f;

        [Header("Ferreiro (design, seção 5)")]
        // +1 de dano na arma atual por 10 moedas, até 2 níveis; o nível é de cada arma.
        public int forgeCost = 10;
        public int forgeDamagePerLevel = 1;
        public int forgeMaxLevel = 2;

        [Header("Onigiri (design, seção 5)")]
        public int onigiriCount = 2;
        public int onigiriHeal = 2;
        // Parado comendo: é o risco que faz curar no meio da luta ser uma escolha.
        public float eatDuration = 0.6f;

        [Header("Poder: shuriken (design, seções 4 e 5)")]
        public int kiCharges = 3;
        // Acertos de espada para encher 1 carga: o Ki premia lutar de perto.
        public int kiHitsPerCharge = 3;
        public int shurikenCost = 1;
        public int shurikenDamage = 1;
        public float shurikenSpeed = 10f;
        // Meio tile: o shuriken desenhado tem 16 px, e um corpo menor que o desenho passaria raspando sem acertar.
        public float shurikenRadius = 0.25f;
        public float shurikenSpin = 900f;

        [Header("Poder: Raiton (design, seções 4 e 5)")]
        public int raitonCost = 2;
        // Do círculo ao raio: o aviso que o Raijin dá ao ninja, agora a favor dele.
        public float raitonDelay = 0.3f;
        public int raitonDamage = 3;
        public float raitonRadius = 1f;

        // {0} é o custo em Ki e {1} o dano, lidos dos campos acima; o espaço inseparável segura o número junto da palavra
        // quando a linha da pausa quebra.
        [Header("Descrição dos poderes na pausa (design, seção 4)")]
        public string shurikenDescription = "Shuriken: estrela na mira. {0}\u00A0Ki, dano\u00A0{1}";
        public string raitonDescription = "Raiton: raio no cursor. {0}\u00A0Ki, dano\u00A0{1}";

        [Header("Poder: Fūton (design, seções 4 e 5)")]
        public int futonCost = 1;
        public float futonRadius = 3f;
        // Vezes o empurrão do golpe: com 1, o inimigo anda 0,6 e a lufada não abriria espaço.
        public float futonKnockback = 3f;

        [Header("Impacto (design, seção 5)")]
        public float hitstopDuration = 0.02f;
        public float shakeDuration = 0.1f;
        // 0,125 unidade = 2 px a PPU 16: menos que 1 px some no grid da Pixel Perfect Camera.
        public float shakeStrength = 0.125f;
    }
}
