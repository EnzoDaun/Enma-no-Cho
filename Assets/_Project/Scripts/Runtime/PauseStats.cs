using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Na pausa, ao lado dos controles (design, seção 4): o ninja (vida, os quatro atributos, onigiris, moedas) e a
    // arma da mão (ícone, nome com o nível do ferreiro e as quatro notas em quadradinhos).
    // Lê tudo ao abrir: com o jogo parado nada muda, e ler a cada quadro seria trabalho à toa.
    public class PauseStats : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] Text health;
        [SerializeField] Text ki;
        [SerializeField] Text strength;
        [SerializeField] Text speed;
        [SerializeField] Text onigiris;
        [SerializeField] Text coins;
        [SerializeField] Image weaponIcon;
        [SerializeField] Text weaponName;
        // Cinco quadradinhos por nota, na ordem Dano, Alcance, Velocidade, Área.
        [SerializeField] Image[] squares;
        [SerializeField] Color filled = Color.white;
        [SerializeField] Color empty = new Color(1f, 1f, 1f, 0.2f);

        void OnEnable()
        {
            // Os máximos vêm do Attributes, o dono dos atributos: o Health e o KiMeter só seguem o que ele diz.
            var attributes = player.Attributes;
            health.text = "Vida " + player.CurrentHealth + "/" + attributes.Health;
            ki.text = "Ki " + player.Ki + "/" + attributes.Ki;
            strength.text = "Força " + attributes.Strength;
            speed.text = "Velocidade " + attributes.Speed;
            onigiris.text = "Onigiris " + player.Onigiris;
            coins.text = "Moedas " + player.Wallet.Coins;

            var weapon = player.Weapon;
            weaponIcon.sprite = weapon.groundSprite;
            // Um pixel do desenho por pixel do Canvas; o SetNativeSize deixava a arma 6,25 vezes maior.
            weaponIcon.rectTransform.sizeDelta = weapon.groundSprite.rect.size;
            int level = player.Forge.Level(weapon);
            weaponName.text = level > 0 ? weapon.displayName + " +" + level : weapon.displayName;
            var s = player.ScoresOf(weapon);
            var scores = new[] { s.Damage, s.Reach, s.Speed, s.Area };
            for (int i = 0; i < squares.Length; i++)
                squares[i].color = i % 5 < scores[i / 5] ? filled : empty;

            // Mede o painel depois de trocar o ícone e os textos: a lança é mais alta e o sai mais largo.
            // Sem esta chamada, a medida dependeria de qual OnEnable o Unity roda primeiro.
            var fit = GetComponent<PanelFit>();
            if (fit != null)
                fit.Fit();
        }
    }
}
