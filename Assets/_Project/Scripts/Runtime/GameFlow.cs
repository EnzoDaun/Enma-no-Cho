using System.Collections;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Tribunal → Sala 1 → Sala 2 → Arena (design, seção 3); Game Over e Vitória são painéis desta cena.
    public class GameFlow : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        // O tribunal é uma sala sem inimigos e sem saída: o diálogo é que leva à Sala 1.
        [SerializeField] RoomController tribunal;
        [SerializeField] DialogBox dialog;
        // Falas de Enma (design, seção 1): abertura na primeira vez, renascimento depois de cada morte.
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

        Rigidbody2D playerBody;
        int roomIndex = -1;

        void Awake()
        {
            playerBody = player.GetComponent<Rigidbody2D>();
            player.Died += OnPlayerDied;
            dialog.Finished += LeaveTribunal;
            if (oni != null)
                oni.Died += ShowVictory;
            foreach (var room in rooms)
            {
                room.gameObject.SetActive(false);
                room.Exited += NextRoom;
            }
            gameOverPanel.SetActive(false);
            victoryPanel.SetActive(false);
        }

        void Start()
        {
            // No Start, e não no Awake, porque o PlayerController precisa ter rodado o próprio Awake antes do OnDisable.
            // Só o componente desliga, nunca o GameObject: o MonkBrain acha o ninja com FindAnyObjectByType, que ignora objeto inativo.
            player.enabled = false;
            Enter(tribunal);
            if (tribunalControls != null)
                tribunalControls.SetActive(true);
            dialog.Begin(new TribunalLines(openingLines, rebirthLines).For(RunProgress.Deaths));
        }

        public void ShowVictory()
        {
            player.enabled = false;
            victoryPanel.SetActive(true);
        }

        void LeaveTribunal()
        {
            tribunal.gameObject.SetActive(false);
            if (tribunalControls != null)
                tribunalControls.SetActive(false);
            NextRoom();
        }

        void NextRoom()
        {
            if (roomIndex >= 0)
                rooms[roomIndex].gameObject.SetActive(false);

            roomIndex++;
            if (roomIndex >= rooms.Length)
                return;

            // O ninja liga antes da sala: o Awake dos monges procura o ninja no instante em que a sala ativa.
            player.enabled = true;
            Enter(rooms[roomIndex]);
        }

        void Enter(RoomController room)
        {
            // Pelo Rigidbody2D, e não pelo transform, para a física não devolver o ninja à posição antiga.
            playerBody.position = room.EntryPoint.position;
            playerBody.linearVelocity = Vector2.zero;
            var center = room.transform.position;
            cam.transform.position = new Vector3(center.x, center.y, cam.transform.position.z);
            room.gameObject.SetActive(true);
            if (music != null)
                music.Play(room.Music);
        }

        void OnPlayerDied()
        {
            // Contada antes da recarga: o "Tentar de novo" recarrega a cena e o tribunal lê o contador no Start.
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
