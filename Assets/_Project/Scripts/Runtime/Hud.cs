using System.Collections.Generic;
using System.Text;
using Game.Core;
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
        [Header("Arma (design, seção 4)")]
        // O quadro da arma fica logo depois do último coração, e anda junto quando a vida máxima cresce.
        [SerializeField] RectTransform weaponFrame;
        [SerializeField] Image weaponIcon;
        [SerializeField] float weaponFrameGap = 2f;
        // Em cima da arma no chão, quando ela é o objeto do E: o nome e só as notas que mudam.
        [SerializeField] Text compareText;
        [SerializeField] float compareHeight = 1.5f;
        [SerializeField] Color better = new Color(0.45f, 0.9f, 0.4f);
        [SerializeField] Color worse = new Color(1f, 0.4f, 0.35f);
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
        WeaponStats shownWeapon;
        WeaponStats comparedHeld, comparedOther;
        Camera cam;
        RectTransform rect;
        readonly StringBuilder compare = new StringBuilder();

        void Awake()
        {
            barRestPosition = ((RectTransform)bossBar.transform).anchoredPosition;
            cam = Camera.main;
            rect = (RectTransform)transform;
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

            UpdateWeapon(max);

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

        void UpdateWeapon(int maxHearts)
        {
            if (weaponFrame == null)
                return;
            var heartSize = heartFull.rect.width + heartSpacing;
            weaponFrame.anchoredPosition = new Vector2(heartRow.anchoredPosition.x + maxHearts * heartSize + weaponFrameGap, weaponFrame.anchoredPosition.y);
            if (player.Weapon != shownWeapon)
            {
                shownWeapon = player.Weapon;
                weaponIcon.sprite = shownWeapon.groundSprite;
                // Um pixel do desenho por pixel do Canvas, como os corações: o SetNativeSize usa a referência
                // de 100 px por unidade do Canvas e deixava a arma 6,25 vezes maior.
                weaponIcon.rectTransform.sizeDelta = shownWeapon.groundSprite.rect.size;
            }

            var pickup = Interactable.FocusedNow as WeaponPickup;
            bool comparing = pickup != null && pickup.Weapon != null;
            compareText.gameObject.SetActive(comparing);
            if (!comparing)
                return;
            if (pickup.Weapon != comparedOther || player.Weapon != comparedHeld)
            {
                comparedHeld = player.Weapon;
                comparedOther = pickup.Weapon;
                compareText.text = Comparison(comparedHeld, comparedOther);
            }
            // Pixel inteiro, como o resto do Canvas: meio pixel borraria a letra.
            Vector2 screen = cam.WorldToScreenPoint(pickup.transform.position + Vector3.up * compareHeight);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, null, out var local);
            ((RectTransform)compareText.transform).anchoredPosition = new Vector2(Mathf.Round(local.x), Mathf.Round(local.y));
        }

        // "Lança" e, embaixo, "Dano +1 Alc +3 Vel -2 Área -2" em verde ou vermelho; sem diferença, "igual".
        string Comparison(WeaponStats held, WeaponStats other)
        {
            compare.Clear();
            compare.Append(other.displayName).Append('\n');
            var changes = WeaponRating.Difference(held.Scores, other.Scores);
            if (changes.Count == 0)
                compare.Append("igual");
            for (int i = 0; i < changes.Count; i++)
            {
                var c = changes[i];
                if (i > 0)
                    compare.Append(' ');
                compare.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(c.Delta > 0 ? better : worse)).Append('>')
                    .Append(ShortName(c.Stat)).Append(c.Delta > 0 ? " +" : " ").Append(c.Delta).Append("</color>");
            }
            return compare.ToString();
        }

        static string ShortName(WeaponStat stat) =>
            stat == WeaponStat.Damage ? "Dano" : stat == WeaponStat.Reach ? "Alc" : stat == WeaponStat.Speed ? "Vel" : "Área";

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
