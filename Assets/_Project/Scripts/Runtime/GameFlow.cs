using System.Collections;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Prólogo e tribunal → as salas do mundo, em ordem (design, seção 3); Game Over e Vitória são painéis desta cena.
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
        // O mundo é o dono do nome e da ordem das salas (design, seção 8).
        [SerializeField] WorldDefinition world;
        // As instâncias das salas do mundo nesta cena, na ordem do asset; o Awake confere as duas.
        [SerializeField] RoomController[] rooms;
        // A arena não tem saída: quem encerra o jogo é a morte do Oni.
        [SerializeField] OniBrain oni;
        [SerializeField] Camera cam;
        [SerializeField] MusicPlayer music;
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] GameObject victoryPanel;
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

        Rigidbody2D playerBody;
        RoomController current;
        int roomIndex = -1;

        void Awake()
        {
            playerBody = player.GetComponent<Rigidbody2D>();
            player.Died += OnPlayerDied;
            CheckRoomsMatchWorld();
            if (oni != null)
                oni.Died += ShowVictory;
            foreach (var room in rooms)
            {
                room.gameObject.SetActive(false);
                room.Exited += NextRoom;
            }
            tribunal.gameObject.SetActive(false);
            if (prologue != null)
                prologue.gameObject.SetActive(false);
            gameOverPanel.SetActive(false);
            victoryPanel.SetActive(false);
            roomTitle.gameObject.SetActive(false);
        }

        void Start()
        {
            // No Start, e não no Awake, porque o PlayerController precisa ter rodado o próprio Awake antes do OnDisable.
            // Só o componente desliga, nunca o GameObject: o MonkBrain acha o ninja com FindAnyObjectByType, que ignora objeto inativo.
            player.enabled = false;

            if (opening != null && !RunProgress.OpeningSeen)
            {
                opening.Finished += OnOpeningFinished;
                opening.Play();
                return;
            }

            StartCoroutine(TribunalTalk());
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

        public void ShowVictory()
        {
            player.enabled = false;
            victoryPanel.SetActive(true);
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

        // A cena guarda as instâncias e o asset guarda a ordem: se os dois divergem, a ordem jogada
        // não seria a do mundo. Os nomes batem porque cada instância leva o nome do prefab dela.
        void CheckRoomsMatchWorld()
        {
            if (world == null)
            {
                Debug.LogError("GameFlow sem WorldDefinition: as salas não têm mundo.", this);
                return;
            }
            bool same = rooms.Length == world.Rooms.Count;
            for (int i = 0; same && i < rooms.Length; i++)
                same = rooms[i] != null && world.Rooms[i] != null && rooms[i].name == world.Rooms[i].name;
            if (!same)
            {
                var scene = new List<string>();
                foreach (var r in rooms)
                    scene.Add(r != null ? r.name : "(vazio)");
                var asset = new List<string>();
                foreach (var r in world.Rooms)
                    asset.Add(r != null ? r.name : "(vazio)");
                Debug.LogError($"As salas da cena [{string.Join(", ", scene)}] não batem com as de {world.name} [{string.Join(", ", asset)}].", this);
            }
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
