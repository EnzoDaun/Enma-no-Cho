using System.Collections;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Prólogo e tribunal → as salas do mundo, em ordem (design, seção 3); o Game Over é painel desta cena.
    public class GameFlow : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        // O tribunal é uma sala sem inimigos e sem saída: o diálogo é que leva à Sala 1.
        [SerializeField] RoomController tribunal;
        // O campo da emboscada, onde a abertura começa (design, seção 1).
        [SerializeField] RoomController prologue;
        // A abertura só toca em jogo novo; sem ela na cena, o tribunal usa as falas de abertura abaixo.
        [SerializeField] CutscenePlayer opening;
        [SerializeField] DialogBox dialog;
        // Falas de Enma no tribunal (design, seção 1): abertura e renascimento, ditas por Enma.
        [SerializeField, TextArea] string[] openingLines;
        [SerializeField, TextArea] string[] rebirthLines;
        // Os mundos em ordem (design, seção 3): cada um é dono do nome e da ordem das salas dele (seção 8). As salas
        // são montadas em jogo ao entrar no mundo, e renascer, que recarrega a cena, as traz de volta do zero.
        [SerializeField] WorldDefinition[] worlds;
        // O santuário de Jizō, entre um mundo e o seguinte, com o nome na tela, como o dos mundos (seção 3).
        [SerializeField] RoomController sanctuaryPrefab;
        // Acha pelo nome a arma e os itens do save (SF-02).
        [SerializeField] GameCatalog catalog;
        [SerializeField] string sanctuaryTitle = "Santuário de Jizō";
        // Onde as salas montadas ficam; o santuário vai longe das salas do mundo, do prólogo, do tribunal e da margem do final.
        [SerializeField] Transform roomsRoot;
        [SerializeField] Vector2 sanctuaryOffset = new Vector2(-120f, 0f);
        [SerializeField] Camera cam;
        [SerializeField] MusicPlayer music;
        [SerializeField] GameObject gameOverPanel;
        // O clipe é o dono da duração da morte; copiar o número aqui deixaria os dois divergirem.
        [SerializeField] AnimationClip playerDeathClip;

        [Header("Passagem entre salas (design, seção 3)")]
        [SerializeField] ScreenFader fader;
        // O nome em letras grandes; o enfeite é filho dele e aparece junto.
        [SerializeField] Text roomTitle;
        [SerializeField] float titleDuration = 1.2f;
        [SerializeField] float fadeInDuration = 0.8f;
        // Dentro do mundo a câmera desliza até a sala vizinha, sem tela preta.
        [SerializeField] float slideDuration = 0.5f;

        // A pausa e a barra do chefe consultam isto: a pausa não abre enquanto a sala nova aparece,
        // e a barra só entra quando a câmera termina de chegar.
        public bool InPassage { get; private set; }

        // A primeira sala do Mundo 1, onde o painel dos controles aparece (as salas são montadas em jogo, MU-07).
        public bool InFirstRoom => world == worlds[0] && rooms.Length > 0 && current == rooms[0];

        Rigidbody2D playerBody;
        RoomController current;
        int roomIndex = -1;
        WorldDefinition world;
        RoomController[] rooms = new RoomController[0];
        RoomController sanctuary;
        bool leavingArena;

        void Awake()
        {
            playerBody = player.GetComponent<Rigidbody2D>();
            player.Died += OnPlayerDied;
            BuildWorld(CurrentWorld());
            tribunal.gameObject.SetActive(false);
            if (prologue != null)
                prologue.gameObject.SetActive(false);
            gameOverPanel.SetActive(false);
            roomTitle.gameObject.SetActive(false);
        }

        void Start()
        {
            // No Start, e não no Awake, porque o PlayerController precisa ter rodado o próprio Awake antes do OnDisable.
            // Só o componente desliga, nunca o GameObject: o MonkBrain acha o ninja com FindAnyObjectByType, que ignora objeto inativo.
            player.enabled = false;
            if (RunProgress.Saved != null)
                Restore(RunProgress.Saved);

            // "Continuar" começa no santuário, sem abertura e sem tribunal (design, seção 3).
            if (RunProgress.TakeSanctuaryStart())
            {
                StartCoroutine(EnterSanctuary());
                return;
            }

            if (opening != null && !RunProgress.OpeningSeen)
            {
                opening.Finished += OnOpeningFinished;
                opening.Play();
                return;
            }

            StartCoroutine(TribunalTalk());
        }

        // Renascer e "Continuar" voltam só com o que o altar salvou (design, seção 3): a cena nasce com a katana e sem
        // moedas, e o save põe o resto.
        void Restore(SaveData data)
        {
            var weapon = catalog.Weapon(data.weapon);
            if (weapon != null)
                player.Equip(weapon);
            player.Forge.Restore(player.Weapon, data.weaponLevel);
            player.Wallet.Add(data.coins);
            // Na ordem dos espaços: na troca seguinte sai o do primeiro (SF-01).
            foreach (var name in data.equipment)
            {
                var item = catalog.Item(name);
                if (item != null)
                    player.PickUp(item);
            }
            foreach (var name in data.amulets)
            {
                var item = catalog.Item(name);
                if (item != null)
                    player.AddAmulet(item);
            }
            player.HealFull();
        }

        // Depois de renascer, o tribunal também entra pela passagem; sem ela ele aparecia de uma vez.
        IEnumerator TribunalTalk()
        {
            yield return EnterRoom(tribunal, false, null);
            // A caixa também serve a abertura, que termina uma fala por vez: só esta conversa leva à Sala 1.
            dialog.Finished += OnTribunalTalkFinished;
            dialog.Begin(EnmaLines(new TribunalLines(openingLines, rebirthLines).For(RunProgress.Deaths)));
        }

        // Entrar num lugar novo passa por aqui (design, seção 3): preto, sala montada por trás, o nome do
        // mundo quando é a entrada dele, fade. O tempo fica parado até o fim do fade, para nenhum inimigo
        // agir enquanto a sala aparece.
        IEnumerator EnterRoom(RoomController room, bool giveControl, string title)
        {
            InPassage = true;
            // Desligado, o ninja ainda é achado pelos monges: o FindAnyObjectByType acha componente
            // desligado num objeto ativo (medido em 2026-10-06).
            player.enabled = false;
            fader.SetBlack();
            Time.timeScale = 0f;
            ShowRoom(room);

            if (!string.IsNullOrEmpty(title))
            {
                roomTitle.text = title;
                roomTitle.gameObject.SetActive(true);
                yield return new WaitForSecondsRealtime(titleDuration);
                roomTitle.gameObject.SetActive(false);
            }

            yield return fader.FadeTo(0f, fadeInDuration);
            Time.timeScale = 1f;
            InPassage = false;
            if (giveControl)
                player.enabled = true;
        }

        // Ativa a sala, desliga a anterior, leva o ninja à entrada e a câmera ao centro. A abertura usa
        // para ir do campo da emboscada ao tribunal.
        public void ShowRoom(RoomController room)
        {
            if (current != null && current != room)
                current.gameObject.SetActive(false);
            current = room;

            PlacePlayer(room.EntryPoint.position);
            var center = room.transform.position;
            cam.transform.position = new Vector3(center.x, center.y, cam.transform.position.z);
            room.gameObject.SetActive(true);
            if (music != null)
                music.Play(room.Music);
        }

        // Pelo Rigidbody2D, para a física não devolver o ninja à posição antiga, e pelo transform também:
        // com o tempo parado não há passo da física, e o corpo interpolado deixava o desenho na sala
        // anterior até o fim da passagem (medido em 2026-10-06: na entrada do mundo, o desenho ficou no
        // prólogo do quadro 375 ao 757 e só pulou para a sala dois quadros depois de o tempo voltar).
        void PlacePlayer(Vector2 position)
        {
            playerBody.position = position;
            playerBody.linearVelocity = Vector2.zero;
            player.transform.position = position;
        }

        // Troca dentro do mundo (design, seção 3): o tempo para, a câmera desliza até a sala vizinha e o
        // ninja aparece logo depois da porta. As duas salas ficam ativas no deslize; a de trás, que tem a
        // porta fechada, desliga no fim.
        IEnumerator SlideToRoom(RoomController room)
        {
            InPassage = true;
            player.enabled = false;
            Time.timeScale = 0f;
            var previous = current;
            room.gameObject.SetActive(true);
            PlacePlayer(room.EntryPoint.position);

            var from = cam.transform.position;
            var to = new Vector3(room.transform.position.x, room.transform.position.y, from.z);
            for (float t = 0f; t < slideDuration; t += Time.unscaledDeltaTime)
            {
                cam.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / slideDuration));
                yield return null;
            }
            cam.transform.position = to;

            if (previous != null && previous != room)
                previous.gameObject.SetActive(false);
            current = room;
            if (music != null)
                music.Play(room.Music);
            Time.timeScale = 1f;
            InPassage = false;
            player.enabled = true;
        }

        void OnOpeningFinished()
        {
            opening.Finished -= OnOpeningFinished;
            RunProgress.MarkOpeningSeen();
            NextRoom();
        }

        void OnTribunalTalkFinished()
        {
            dialog.Finished -= OnTribunalTalkFinished;
            NextRoom();
        }

        // O primeiro mundo cujo chefe ainda vive (design, seção 3, "Onde se renasce").
        static int CurrentWorld() => WorldProgress.Current(RunProgress.Defeated(Guardian.Fujin), RunProgress.Defeated(Guardian.Raijin));

        // As salas do mundo, criadas do asset e encaixadas pelo WorldLayout com o texto de cada uma, como o RoomBuilder
        // encaixava a cena; desligadas até a vez delas.
        void BuildWorld(int index)
        {
            foreach (var old in rooms)
                if (old != null)
                    Destroy(old.gameObject);
            world = worlds[index];
            var layouts = new List<RoomLayout>();
            foreach (var prefab in world.Rooms)
                layouts.Add(RoomLayout.Parse(prefab.LayoutText.text));
            var places = WorldLayout.Place(layouts);
            rooms = new RoomController[world.Rooms.Count];
            for (int i = 0; i < rooms.Length; i++)
            {
                var offset = new Vector3(places[i].X - places[0].X, places[i].Y - places[0].Y, 0f);
                rooms[i] = Instantiate(world.Rooms[i], roomsRoot.position + offset, Quaternion.identity, roomsRoot);
                rooms[i].name = world.Rooms[i].name;
                rooms[i].gameObject.SetActive(false);
                rooms[i].Exited += NextRoom;
            }
            roomIndex = -1;
        }

        // A saída da arena é o vão do torii no alto, que o selo abre quando o chefe morre (CH-05): passar da borda de
        // cima leva ao santuário. Do último mundo não se vai ao santuário: a Vitória vem pelas moedas do Oni.
        void Update()
        {
            if (InPassage || leavingArena || rooms.Length == 0 || current != rooms[rooms.Length - 1] || world == worlds[worlds.Length - 1])
                return;
            if (player.transform.position.y > current.transform.position.y + RoomLayout.Height / 2f)
            {
                leavingArena = true;
                StartCoroutine(EnterSanctuary());
            }
        }

        // Um santuário novo a cada visita: a saída de uma sala só dispara uma vez, e o boneco e os NPCs voltam do zero.
        IEnumerator EnterSanctuary()
        {
            if (sanctuary != null)
                Destroy(sanctuary.gameObject);
            sanctuary = Instantiate(sanctuaryPrefab, roomsRoot.position + (Vector3)sanctuaryOffset, Quaternion.identity, roomsRoot);
            sanctuary.name = sanctuaryPrefab.name;
            sanctuary.Exited += OnSanctuaryExited;
            yield return EnterRoom(sanctuary, true, sanctuaryTitle);
            leavingArena = false;
        }

        // O torii da direita do santuário leva ao mundo seguinte, com o nome dele na tela.
        void OnSanctuaryExited()
        {
            BuildWorld(CurrentWorld());
            NextRoom();
        }

        void NextRoom()
        {
            roomIndex++;
            if (roomIndex >= rooms.Length)
                return;

            // A primeira sala é a entrada do mundo, com tela preta e o nome dele; as outras são vizinhas
            // da anterior, e a câmera só desliza até elas.
            if (roomIndex == 0)
                StartCoroutine(EnterRoom(rooms[roomIndex], true, world.DisplayName));
            else
                StartCoroutine(SlideToRoom(rooms[roomIndex]));
        }

        static List<DialogLine> EnmaLines(string[] texts)
        {
            var lines = new List<DialogLine>(texts.Length);
            foreach (var text in texts)
                lines.Add(new DialogLine(Speaker.Enma, text));
            return lines;
        }

        void OnPlayerDied()
        {
            // Contada antes da recarga: o "Renascer" recarrega a cena e o tribunal lê o contador no Start.
            RunProgress.RecordDeath();
            StartCoroutine(ShowGameOverAfterDeath());
        }

        IEnumerator ShowGameOverAfterDeath()
        {
            yield return new WaitForSeconds(playerDeathClip.length);
            gameOverPanel.SetActive(true);
        }
    }
}
