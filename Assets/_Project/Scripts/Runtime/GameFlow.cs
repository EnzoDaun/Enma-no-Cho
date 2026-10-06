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

        // A pausa consulta isto: ela não abre enquanto a sala nova está sendo mostrada.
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

            // Pelo Rigidbody2D, e não pelo transform, para a física não devolver o ninja à posição antiga.
            playerBody.position = room.EntryPoint.position;
            playerBody.linearVelocity = Vector2.zero;
            var center = room.transform.position;
            cam.transform.position = new Vector3(center.x, center.y, cam.transform.position.z);
            room.gameObject.SetActive(true);
            if (music != null)
                music.Play(room.Music);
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

            // Só a primeira sala mostra o nome: quem tem nome é o mundo, e não cada sala.
            StartCoroutine(EnterRoom(rooms[roomIndex], true, roomIndex == 0 ? world.DisplayName : null));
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
