using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Na pausa, ao lado dos controles (design, seção 4): o ninja (vida, onigiris, moedas) e a arma da mão
    // (ícone, nome e as quatro notas em quadradinhos). O nível no ferreiro entra com a Tarefa 26.
    // Lê tudo ao abrir: com o jogo parado nada muda, e ler a cada quadro seria trabalho à toa.
    public class PauseStats : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] Text health;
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
            health.text = "Vida " + player.CurrentHealth + "/" + player.MaxHealth;
            onigiris.text = "Onigiris " + player.Onigiris;
            coins.text = "Moedas " + player.Wallet.Coins;

            var weapon = player.Weapon;
            weaponIcon.sprite = weapon.groundSprite;
            // Um pixel do desenho por pixel do Canvas; o SetNativeSize deixava a arma 6,25 vezes maior.
            weaponIcon.rectTransform.sizeDelta = weapon.groundSprite.rect.size;
            weaponName.text = weapon.displayName;
            var s = weapon.Scores;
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
