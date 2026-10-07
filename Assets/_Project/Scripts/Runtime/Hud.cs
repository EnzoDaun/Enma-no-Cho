using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // HUD (design, seção 4): corações, onigiris e moedas do ninja no canto superior esquerdo e a barra do chefe embaixo,
    // sobre a fileira de parede de baixo da arena: no topo e larga, ela cobria a área de luta.
    // Lê a vida dos componentes a cada quadro e não guarda cópia: uma cópia ficaria velha a cada golpe.
    public class Hud : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] OniBrain oni;
        [SerializeField] RectTransform heartRow;
        [SerializeField] Sprite heartFull;
        [SerializeField] Sprite heartEmpty;
        [SerializeField] int heartSpacing = 1;
        // Embaixo dos corações: o onigiri comido fica apagado, para o jogador ver quantos ainda tem.
        [SerializeField] RectTransform onigiriRow;
        [SerializeField] Sprite onigiri;
        [SerializeField] Color spentOnigiri = new Color(1f, 1f, 1f, 0.25f);
        // Embaixo dos onigiris: o ícone da moeda fica na cena, e só o número muda.
        [SerializeField] Text coinCount;
        [Header("Barra do chefe (design, seção 4)")]
        [SerializeField] GameObject bossBar;
        [SerializeField] RectTransform bossFill;
        // Largura do vão de dentro da moldura, onde corre o recheio.
        [SerializeField] float bossBarWidth = 88f;
        // A parte perdida fica clara um instante e desce até a vida nova: o jogador vê quanto tirou.
        [SerializeField] RectTransform bossTrail;
        [SerializeField] float trailHold = 0.4f;
        [SerializeField] float trailSpeed = 120f;
        [SerializeField] RectTransform phaseMark;
        [SerializeField] float slideDuration = 0.4f;
        // A barra só entra depois do fade da arena, quando o ninja ganha o controle.
        [SerializeField] GameFlow flow;

        readonly List<Image> hearts = new List<Image>();
        readonly List<Image> onigiris = new List<Image>();
        float trailWidth;
        float lastWidth;
        float trailHoldUntil;
        float shownAt = float.NegativeInfinity;
        Vector2 barRestPosition;
        bool barWasVisible;
        // O texto só é refeito quando o saldo muda: montar a string a cada quadro geraria lixo à toa.
        int shownCoins = -1;

        void Awake()
        {
            barRestPosition = ((RectTransform)bossBar.transform).anchoredPosition;
        }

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

            while (onigiris.Count < player.MaxOnigiris)
                onigiris.Add(CreateIcon(onigiriRow, onigiri, "Onigiri", onigiris.Count));
            for (int i = 0; i < onigiris.Count; i++)
                onigiris[i].color = i < player.Onigiris ? Color.white : spentOnigiri;

            if (player.Wallet.Coins != shownCoins)
            {
                shownCoins = player.Wallet.Coins;
                coinCount.text = shownCoins.ToString();
            }

            // Só na arena, com o Oni vivo; desligado ou fora da sala atual ele não tem vida para ler.
            bool bossVisible = oni != null && oni.isActiveAndEnabled && oni.CurrentHealth > 0
                && (flow == null || !flow.InPassage);
            bossBar.SetActive(bossVisible);
            if (bossVisible)
                UpdateBossBar();
            barWasVisible = bossVisible;
        }

        void UpdateBossBar()
        {
            // Largura inteira: o Canvas está em escala inteira e meio pixel borraria a borda.
            float width = Mathf.Round(bossBarWidth * oni.CurrentHealth / oni.MaxHealth);
            bossFill.sizeDelta = new Vector2(width, bossFill.sizeDelta.y);

            if (!barWasVisible)
            {
                shownAt = Time.time;
                trailWidth = width;
                lastWidth = width;
                phaseMark.anchoredPosition = new Vector2(
                    bossFill.anchoredPosition.x + Mathf.Round(bossBarWidth * oni.PhaseTwoThreshold), phaseMark.anchoredPosition.y);
            }

            // O rastro guarda só a própria largura; a vida continua vindo do Oni a cada quadro.
            // Cada golpe novo segura o rastro de novo, para golpes seguidos se somarem na parte clara.
            if (width < lastWidth)
                trailHoldUntil = Time.time + trailHold;
            if (width >= trailWidth)
                trailWidth = width;
            else if (Time.time >= trailHoldUntil)
                trailWidth = Mathf.MoveTowards(trailWidth, width, trailSpeed * Time.deltaTime);
            lastWidth = width;
            bossTrail.sizeDelta = new Vector2(Mathf.Round(trailWidth), bossTrail.sizeDelta.y);

            // Entra deslizando de baixo (design, seção 4); posição em pixel inteiro, como o resto do Canvas.
            float t = Mathf.Clamp01((Time.time - shownAt) / slideDuration);
            // Começa logo abaixo da borda da tela: a altura da barra mais a folga dela até a borda de baixo.
            float height = ((RectTransform)bossBar.transform).sizeDelta.y + barRestPosition.y;
            float offset = -Mathf.Round((1f - t) * (1f - t) * height);
            ((RectTransform)bossBar.transform).anchoredPosition = barRestPosition + new Vector2(0f, offset);
        }

        Image CreateHeart(int index) => CreateIcon(heartRow, heartFull, "Heart", index);

        Image CreateIcon(RectTransform row, Sprite sprite, string prefix, int index)
        {
            var go = new GameObject(prefix + index, typeof(RectTransform), typeof(Image));
            go.layer = row.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(row, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            float size = sprite.rect.width;
            rt.sizeDelta = new Vector2(size, sprite.rect.height);
            rt.anchoredPosition = new Vector2(index * (size + heartSpacing), 0f);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }
    }
}
