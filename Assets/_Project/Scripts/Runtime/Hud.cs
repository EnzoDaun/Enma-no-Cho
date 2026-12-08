using System.Collections.Generic;
using System.Text;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // HUD (design, seção 4): corações, onigiris, Ki e moedas do ninja no canto superior esquerdo e a barra do chefe embaixo,
    // sobre a fileira de parede de baixo da arena: no topo e larga, ela cobria a área de luta.
    // Lê a vida dos componentes a cada quadro e não guarda cópia: uma cópia ficaria velha a cada golpe.
    public class Hud : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        // Some na pausa: os espaços de equipável ficam no alto da tela, embaixo do título "Pausa", e a pausa já repete
        // vida, Ki, moedas e arma, com os atributos mostrando o efeito dos equipáveis.
        [SerializeField] CanvasGroup group;
        [SerializeField] RectTransform heartRow;
        [SerializeField] Sprite heartFull;
        [SerializeField] Sprite heartEmpty;
        [SerializeField] int heartSpacing = 1;
        // Embaixo dos corações: o onigiri comido fica apagado, para o jogador ver quantos ainda tem.
        [SerializeField] RectTransform onigiriRow;
        [SerializeField] Sprite onigiri;
        [SerializeField] Color spentOnigiri = new Color(1f, 1f, 1f, 0.25f);
        // Na linha dos onigiris, logo depois do último: as cargas de Ki do shuriken, com a gasta apagada como o
        // onigiri comido. Sem carga, o tiro é recusado e elas piscam em vermelho, para o botão não parecer quebrado.
        [SerializeField] RectTransform kiRow;
        [SerializeField] Sprite kiIcon;
        [SerializeField] float kiGap = 4f;
        [SerializeField] Color kiRefused = new Color(1f, 0.3f, 0.25f);
        [SerializeField] float kiRefusedDuration = 0.3f;
        // Embaixo dos onigiris: o ícone da moeda fica na cena, e só o número muda.
        [SerializeField] Text coinCount;
        [Header("Arma (design, seção 4)")]
        // O quadro da arma fica logo depois do último coração, e anda junto quando a vida máxima cresce.
        [SerializeField] RectTransform weaponFrame;
        [SerializeField] Image weaponIcon;
        [SerializeField] float weaponFrameGap = 2f;
        // Do centro do objeto até a borda do ícone do E quando ele vai para o lado: meio baú mais uma folga.
        [SerializeField] float promptSide = 10f;
        // O nível do ferreiro no canto do quadro ("+1"); apagado no 0, que é a arma como veio.
        [SerializeField] Text weaponLevel;
        // Os dois equipáveis, em quadrinhos de 32 logo depois do quadro da arma, andando junto com ele (design, seção 4).
        [SerializeField] RectTransform[] equipSlots;
        [SerializeField] Image[] equipIcons;
        [SerializeField] float equipSlotGap = 2f;
        // Em cima da arma no chão, quando ela é o objeto do E, ou ao lado dela perto do HUD: o nome e só as notas que mudam.
        [SerializeField] Text compareText;
        [SerializeField] float compareHeight = 1.5f;
        [SerializeField] Color better = new Color(0.45f, 0.9f, 0.4f);
        [SerializeField] Color worse = new Color(1f, 0.4f, 0.35f);
        // O que o ícone do E e a comparação nunca cobrem: corações, onigiris, cargas de Ki, moedas, o quadro da arma e
        // os equipáveis.
        [SerializeField] RectTransform[] keepClear;
        [SerializeField] float compareMargin = 4f;
        [Header("Número do dano (só o boneco de palha, design, seção 3)")]
        // Modelo desligado na cena; cada golpe no boneco ganha uma cópia, que sobe e some.
        [SerializeField] Text damageNumber;
        [SerializeField] float damageDuration = 0.6f;
        [SerializeField] float damageRise = 8f;
        [Header("Barra do chefe (design, seção 4)")]
        [SerializeField] GameObject bossBar;
        // O nome de cada chefe vem do asset dele (design, seção 4): "Oni do Sanzu".
        [SerializeField] Text bossName;
        [SerializeField] RectTransform bossFill;
        // Largura do vão de dentro da moldura, onde corre o recheio: 72, para o nome mais longo ("Fujin do Portão",
        // 78 px) caber à esquerda sem a barra passar dos 160 px.
        [SerializeField] float bossBarWidth = 72f;
        // A parte perdida fica clara um instante e desce até a vida nova: o jogador vê quanto tirou.
        [SerializeField] RectTransform bossTrail;
        [SerializeField] float trailHold = 0.4f;
        [SerializeField] float trailSpeed = 120f;
        [SerializeField] RectTransform phaseMark;
        [SerializeField] float slideDuration = 0.4f;
        // A barra só entra depois do fade da arena, quando o ninja ganha o controle.
        [SerializeField] GameFlow flow;

        readonly List<Image> hearts = new List<Image>();
        // O que cada espaço mostra agora: o ícone só é trocado quando o equipável muda.
        ItemStats[] shownItems;
        readonly List<Image> onigiris = new List<Image>();
        readonly List<Image> kiIcons = new List<Image>();
        float kiRefusedUntil = float.NegativeInfinity;
        float trailWidth;
        float lastWidth;
        float trailHoldUntil;
        float shownAt = float.NegativeInfinity;
        Vector2 barRestPosition;
        bool barWasVisible;
        // O chefe que a barra mostrou por último: trocar de chefe refaz o nome e a marca da fase.
        IBoss shownBoss;
        // O texto só é refeito quando o saldo muda: montar a string a cada quadro geraria lixo à toa.
        int shownCoins = -1;
        WeaponStats shownWeapon;
        WeaponStats comparedHeld, comparedOther;
        ItemStats describedItem;
        int shownLevel = -1, comparedLevel = -1;
        Camera cam;
        RectTransform rect;
        readonly StringBuilder compare = new StringBuilder();
        readonly Vector3[] corners = new Vector3[4];
        readonly List<HudBox> hudParts = new List<HudBox>();
        readonly List<(Text text, Vector3 world, float start)> damages = new List<(Text, Vector3, float)>();

        void Awake()
        {
            barRestPosition = ((RectTransform)bossBar.transform).anchoredPosition;
            cam = Camera.main;
            rect = (RectTransform)transform;
        }

        void OnEnable() => player.KiRefused += FlashKi;
        void OnDisable() => player.KiRefused -= FlashKi;

        // Em tempo real, como o cursor: a pausa do acerto não pode segurar o aviso.
        void FlashKi() => kiRefusedUntil = Time.unscaledTime + kiRefusedDuration;

        void LateUpdate()
        {
            group.alpha = PauseMenu.IsPaused ? 0f : 1f;
            if (PauseMenu.IsPaused)
                return;

            // A vida máxima muda com o atributo Vida (os equipáveis e os amuletos): os corações acompanham.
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

            UpdateKi();
            UpdateWeapon(max);
            UpdateHudParts();
            var prompt = PlacePrompt();
            UpdateComparison(prompt);
            UpdateEquipment();
            UpdateDamages();

            if (player.Wallet.Coins != shownCoins)
            {
                shownCoins = player.Wallet.Coins;
                coinCount.text = shownCoins.ToString();
            }

            // Só na arena, com o chefe vivo; desligado ou fora da sala atual ele não tem vida para ler.
            var boss = Bosses.Current;
            bool bossVisible = boss != null && ((Behaviour)boss).isActiveAndEnabled && boss.CurrentHealth > 0
                && (flow == null || !flow.InPassage);
            bossBar.SetActive(bossVisible);
            if (bossVisible)
                UpdateBossBar(boss);
            barWasVisible = bossVisible;
        }

        void UpdateKi()
        {
            if (kiRow == null)
                return;
            float onigiriSize = onigiri.rect.width + heartSpacing;
            kiRow.anchoredPosition = new Vector2(onigiriRow.anchoredPosition.x + player.MaxOnigiris * onigiriSize + kiGap, onigiriRow.anchoredPosition.y);
            // Do tamanho das cargas: a linha está no keepClear, e larga demais tiraria a comparação de um lugar livre.
            kiRow.sizeDelta = new Vector2(player.MaxKi * (kiIcon.rect.width + heartSpacing), kiRow.sizeDelta.y);
            while (kiIcons.Count < player.MaxKi)
                kiIcons.Add(CreateIcon(kiRow, kiIcon, "Ki", kiIcons.Count));
            bool refused = Time.unscaledTime < kiRefusedUntil;
            // O máximo cai quando sai a Contas de Oração: as cargas acima dele somem, como os corações.
            for (int i = 0; i < kiIcons.Count; i++)
            {
                kiIcons[i].gameObject.SetActive(i < player.MaxKi);
                kiIcons[i].color = refused ? kiRefused : i < player.Ki ? Color.white : spentOnigiri;
            }
        }

        void UpdateWeapon(int maxHearts)
        {
            if (weaponFrame == null)
                return;
            var heartSize = heartFull.rect.width + heartSpacing;
            // Depois do último coração ou da última carga de Ki, o que acabar mais à direita: o quadro desce até a
            // linha das cargas, e com 6 corações e 5 cargas a 5ª ficava embaixo dele.
            float heartsEnd = heartRow.anchoredPosition.x + maxHearts * heartSize;
            float kiEnd = kiRow != null ? kiRow.anchoredPosition.x + kiRow.sizeDelta.x : heartsEnd;
            weaponFrame.anchoredPosition = new Vector2(Mathf.Max(heartsEnd, kiEnd) + weaponFrameGap, weaponFrame.anchoredPosition.y);
            if (player.Weapon != shownWeapon)
            {
                shownWeapon = player.Weapon;
                weaponIcon.sprite = shownWeapon.groundSprite;
                // Um pixel do desenho por pixel do Canvas, como os corações: o SetNativeSize usa a referência
                // de 100 px por unidade do Canvas e deixava a arma 6,25 vezes maior.
                weaponIcon.rectTransform.sizeDelta = shownWeapon.groundSprite.rect.size;
                // O quadro acompanha a arma: a lança tem 23 px e vazava do quadro fixo. O ícone fica a 2 px da
                // moldura de dentro do nine_path_panel (borda de 6 em cima e à esquerda, 5 embaixo e à direita).
                weaponIcon.rectTransform.anchoredPosition = new Vector2(8f, -8f);
                weaponFrame.sizeDelta = shownWeapon.groundSprite.rect.size + new Vector2(15f, 15f);
                shownLevel = -1;
            }
            int level = player.Forge.Level(shownWeapon);
            if (level != shownLevel)
            {
                shownLevel = level;
                weaponLevel.gameObject.SetActive(level > 0);
                weaponLevel.text = "+" + level;
            }
            float x = weaponFrame.anchoredPosition.x + weaponFrame.sizeDelta.x;
            foreach (var slot in equipSlots)
            {
                x += equipSlotGap;
                slot.anchoredPosition = new Vector2(x, slot.anchoredPosition.y);
                x += slot.sizeDelta.x;
            }
        }

        // As partes do HUD que o ícone do E e a comparação não cobrem, no Canvas, uma vez por quadro.
        void UpdateHudParts()
        {
            hudParts.Clear();
            foreach (var part in keepClear)
            {
                if (part == null || !part.gameObject.activeInHierarchy)
                    continue;
                var r = LocalRect(part);
                hudParts.Add(new HudBox(r.x, r.y, r.width, r.height));
            }
        }

        // O ícone do E do objeto do E: em cima dele, ou ao lado se ali encostar no HUD, que é desenhado por cima do
        // mundo e o cortava. Devolve onde ele ficou, no Canvas, para a comparação começar depois; null sem ícone.
        HudBox? PlacePrompt()
        {
            var focused = Interactable.FocusedNow;
            if (focused == null || focused.Prompt == null)
                return null;
            var prompt = focused.Prompt;
            var home = focused.transform.TransformPoint(focused.PromptHome);
            // Do pivô do ícone até o canto de baixo à esquerda dele, no mundo: o mesmo em cima e ao lado.
            var toMin = prompt.bounds.min - prompt.transform.position;
            Vector2 min = ToLocal(home + toMin), max = ToLocal(home + toMin + prompt.bounds.size);
            var above = new HudBox(min.x, min.y, max.x - min.x, max.y - min.y);
            Vector2 center = ToLocal(focused.transform.position);
            var beside = above.At(center.x + promptSide, center.y - above.Height / 2f);
            var placed = HudPlacement.Place(above, beside, hudParts, compareMargin);
            prompt.transform.position = FromLocal(new Vector2(placed.X, placed.Y)) - toMin;
            return placed;
        }

        // A arma no chão mostra o que muda em relação à da mão; o item no chão, o nome e o efeito (design, seção 4). Os
        // dois usam o mesmo texto e o mesmo lugar, porque só um deles é o objeto do E por vez.
        void UpdateComparison(HudBox? prompt)
        {
            var focused = Interactable.FocusedNow;
            var weaponPickup = focused as WeaponPickup;
            var itemPickup = focused as ItemPickup;
            bool comparing = weaponPickup != null && weaponPickup.Weapon != null;
            bool describing = itemPickup != null && itemPickup.Item != null;
            compareText.gameObject.SetActive(comparing || describing);
            if (!comparing && !describing)
                return;
            if (comparing)
            {
                int level = player.Forge.Level(player.Weapon);
                if (weaponPickup.Weapon != comparedOther || player.Weapon != comparedHeld || level != comparedLevel)
                {
                    comparedHeld = player.Weapon;
                    comparedLevel = level;
                    comparedOther = weaponPickup.Weapon;
                    describedItem = null;
                    compareText.text = Comparison(comparedHeld, comparedOther);
                }
            }
            else if (itemPickup.Item != describedItem)
            {
                // O cache da arma se apaga: voltando a ela, o texto da comparação tem de ser escrito de novo.
                describedItem = itemPickup.Item;
                comparedOther = null;
                compareText.text = describedItem.Description;
            }
            var pickup = (Component)focused;
            float width = compareText.preferredWidth, height = compareText.preferredHeight;
            Vector2 top = ToLocal(pickup.transform.position + Vector3.up * compareHeight);
            var above = new HudBox(top.x - width / 2f, top.y, width, height);
            // Do lado, na altura da arma; depois do ícone do E, se ele também foi para o lado.
            Vector2 center = ToLocal(pickup.transform.position);
            float left = center.x + promptSide;
            if (prompt.HasValue && prompt.Value.X > center.x)
                left = prompt.Value.XMax + compareMargin;
            var beside = new HudBox(left, center.y - height / 2f, width, height);
            var placed = HudPlacement.Place(above, beside, hudParts, compareMargin);
            // Dentro da tela: centrado em cima de um item perto da borda, o começo do texto saía dela e se perdia.
            float x = Mathf.Clamp(placed.X, rect.rect.xMin + compareMargin, rect.rect.xMax - compareMargin - width);
            // Pixel inteiro, como o resto do Canvas: meio pixel borraria a letra. O pivô do texto é o meio de baixo.
            ((RectTransform)compareText.transform).anchoredPosition = new Vector2(Mathf.Round(x + width / 2f), Mathf.Round(placed.Y));
        }

        Vector2 ToLocal(Vector3 world)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, cam.WorldToScreenPoint(world), null, out var local);
            return local;
        }

        Vector3 FromLocal(Vector2 local)
        {
            var world = cam.ScreenToWorldPoint(RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local)));
            world.z = 0f;
            return world;
        }

        void UpdateEquipment()
        {
            if (shownItems == null)
                shownItems = new ItemStats[equipSlots.Length];
            for (int i = 0; i < equipSlots.Length; i++)
            {
                var item = player.Equipment[i];
                if (item == shownItems[i])
                    continue;
                shownItems[i] = item;
                ShowEquipped(i, item != null ? item.icon : null);
            }
        }

        // O número nasce sobre o ponto do mundo e sobe enquanto apaga. Pelo mundo, e não pela tela: a câmera fica
        // parada na sala, mas o tremor do acerto a mexe, e o número treme junto com o boneco.
        public void ShowDamage(Vector3 world, int amount)
        {
            var text = Instantiate(damageNumber, damageNumber.transform.parent);
            text.text = amount.ToString();
            text.gameObject.SetActive(true);
            damages.Add((text, world, Time.time));
            UpdateDamages();
        }

        void UpdateDamages()
        {
            for (int i = damages.Count - 1; i >= 0; i--)
            {
                var (text, world, start) = damages[i];
                float t = (Time.time - start) / damageDuration;
                if (t >= 1f)
                {
                    Destroy(text.gameObject);
                    damages.RemoveAt(i);
                    continue;
                }
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, cam.WorldToScreenPoint(world), null, out var local);
                // Pixel inteiro, como a comparação: meio pixel borraria a letra.
                ((RectTransform)text.transform).anchoredPosition = new Vector2(Mathf.Round(local.x), Mathf.Round(local.y + damageRise * t));
                var color = text.color;
                color.a = 1f - t;
                text.color = color;
            }
        }

        // O ícone no tamanho dele, centralizado no espaço em pixel inteiro: o de 24 do conjunto não estica, e o de 32 da
        // Máscara de Oni ocupa o espaço todo (design, seção 4). Null deixa o espaço vazio, só com a moldura.
        public void ShowEquipped(int slot, Sprite icon)
        {
            var image = equipIcons[slot];
            image.enabled = icon != null;
            if (icon == null)
                return;
            image.sprite = icon;
            var size = icon.rect.size;
            var room = equipSlots[slot].sizeDelta;
            image.rectTransform.sizeDelta = size;
            image.rectTransform.anchoredPosition = new Vector2(Mathf.Floor((room.x - size.x) / 2f), -Mathf.Floor((room.y - size.y) / 2f));
        }

        Rect LocalRect(RectTransform part)
        {
            part.GetWorldCorners(corners);
            Vector2 min = rect.InverseTransformPoint(corners[0]), max = rect.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        // "Lança", embaixo o que melhora (verde) e na outra linha o que piora (vermelho); sem diferença, "igual".
        // Numa linha só, as quatro notas passavam da largura da arma e iam para cima do HUD.
        string Comparison(WeaponStats held, WeaponStats other)
        {
            compare.Clear();
            compare.Append(other.displayName);
            // Cada arma com o nível dela no ferreiro: a katana forjada contra a lança do chão, que começa do 0.
            var changes = WeaponRating.Difference(player.ScoresOf(held), player.ScoresOf(other));
            if (changes.Count == 0)
                compare.Append("\nigual");
            AppendChanges(changes, true);
            AppendChanges(changes, false);
            return compare.ToString();
        }

        void AppendChanges(List<StatChange> changes, bool gains)
        {
            bool first = true;
            foreach (var c in changes)
            {
                if (c.Delta > 0 != gains)
                    continue;
                compare.Append(first ? "\n<color=#" : " <color=#").Append(ColorUtility.ToHtmlStringRGB(gains ? better : worse)).Append('>')
                    .Append(ShortName(c.Stat)).Append(gains ? " +" : " ").Append(c.Delta).Append("</color>");
                first = false;
            }
        }

        static string ShortName(WeaponStat stat) =>
            stat == WeaponStat.Damage ? "Dano" : stat == WeaponStat.Reach ? "Alc" : stat == WeaponStat.Speed ? "Vel" : "Área";

        void UpdateBossBar(IBoss boss)
        {
            // Largura inteira: o Canvas está em escala inteira e meio pixel borraria a borda.
            float width = Mathf.Round(bossBarWidth * boss.CurrentHealth / boss.MaxHealth);
            bossFill.sizeDelta = new Vector2(width, bossFill.sizeDelta.y);

            if (!barWasVisible || boss != shownBoss)
            {
                shownBoss = boss;
                shownAt = Time.time;
                trailWidth = width;
                lastWidth = width;
                bossName.text = boss.DisplayName;
                // O Fujin não tem segunda fase: sem a marca, ela prometeria uma virada que não vem.
                phaseMark.gameObject.SetActive(boss.PhaseTwoThreshold > 0f);
                phaseMark.anchoredPosition = new Vector2(
                    bossFill.anchoredPosition.x + Mathf.Round(bossBarWidth * boss.PhaseTwoThreshold), phaseMark.anchoredPosition.y);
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
