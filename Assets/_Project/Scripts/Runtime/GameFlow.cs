using System.Collections;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Prólogo e tribunal → Sala 1 → Sala 2 → Arena (design, seção 3); Game Over e Vitória são painéis desta cena.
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
        [SerializeField] RoomController[] rooms;
        // A arena não tem saída: quem encerra o jogo é a morte do Oni.
        [SerializeField] OniBrain oni;
        [SerializeField] Camera cam;
        [SerializeField] MusicPlayer music;
        // Os controles ficam na tela só no tribunal (design, seção 3); depois, só na pausa.
        [SerializeField] GameObject tribunalControls;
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
            yield return EnterRoom(tribunal, false);
            if (tribunalControls != null)
                tribunalControls.SetActive(true);
            // A caixa também serve a abertura, que termina uma fala por vez: só esta conversa leva à Sala 1.
            dialog.Finished += OnTribunalTalkFinished;
            dialog.Begin(EnmaLines(new TribunalLines(openingLines, rebirthLines).For(RunProgress.Deaths)));
        }

        // Toda troca de sala passa por aqui (design, seção 3): preto, sala montada por trás, nome, fade.
        // O tempo fica parado até o fim do fade, para nenhum inimigo agir enquanto a sala aparece.
        IEnumerator EnterRoom(RoomController room, bool giveControl)
        {
            InPassage = true;
            // Desligado, o ninja ainda é achado pelos monges: o FindAnyObjectByType acha componente
            // desligado num objeto ativo (medido em 2026-10-06).
            player.enabled = false;
            fader.SetBlack();
            Time.timeScale = 0f;
            ShowRoom(room);

            if (!string.IsNullOrEmpty(room.DisplayName))
            {
                roomTitle.text = room.DisplayName;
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
            LeaveTribunal();
        }

        void OnTribunalTalkFinished()
        {
            dialog.Finished -= OnTribunalTalkFinished;
            LeaveTribunal();
        }

        void LeaveTribunal()
        {
            if (tribunalControls != null)
                tribunalControls.SetActive(false);
            NextRoom();
        }

        void NextRoom()
        {
            roomIndex++;
            if (roomIndex >= rooms.Length)
                return;

            StartCoroutine(EnterRoom(rooms[roomIndex], true));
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
