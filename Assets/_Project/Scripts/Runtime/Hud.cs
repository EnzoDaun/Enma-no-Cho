using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // HUD (design, seção 4): corações do ninja no canto superior esquerdo e a barra do chefe no topo.
    // Lê a vida dos componentes a cada quadro e não guarda cópia: uma cópia ficaria velha a cada golpe.
    public class Hud : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] OniBrain oni;
        [SerializeField] RectTransform heartRow;
        [SerializeField] Sprite heartFull;
        [SerializeField] Sprite heartEmpty;
        [SerializeField] int heartSpacing = 1;
        [SerializeField] GameObject bossBar;
        [SerializeField] RectTransform bossFill;
        [SerializeField] float bossBarWidth = 200f;

        readonly List<Image> hearts = new List<Image>();

        void LateUpdate()
        {
            // A vida máxima muda com o Coração do Oni (Tarefa 26): os corações acompanham.
            int max = player.MaxHealth;
            while (hearts.Count < max)
                hearts.Add(CreateHeart(hearts.Count));
            for (int i = 0; i < hearts.Count; i++)
            {
                hearts[i].gameObject.SetActive(i < max);
                hearts[i].sprite = i < player.CurrentHealth ? heartFull : heartEmpty;
            }

            // Só na arena, com o Oni vivo; desligado ou fora da sala atual ele não tem vida para ler.
            bool bossVisible = oni != null && oni.isActiveAndEnabled && oni.CurrentHealth > 0;
            bossBar.SetActive(bossVisible);
            if (bossVisible)
            {
                // Largura inteira: o Canvas está em escala inteira e meio pixel borraria a borda.
                float width = Mathf.Round(bossBarWidth * oni.CurrentHealth / oni.MaxHealth);
                bossFill.sizeDelta = new Vector2(width, bossFill.sizeDelta.y);
            }
        }

        Image CreateHeart(int index)
        {
            var go = new GameObject("Heart" + index, typeof(RectTransform), typeof(Image));
            go.layer = heartRow.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(heartRow, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            float size = heartFull.rect.width;
            rt.sizeDelta = new Vector2(size, heartFull.rect.height);
            rt.anchoredPosition = new Vector2(index * (size + heartSpacing), 0f);
            var image = go.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }
    }
}
