using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Tribunal → Sala 1 → Sala 2 → Arena (design, seção 3); Game Over e Vitória são painéis desta cena.
    public class GameFlow : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] RoomController[] rooms;
        [SerializeField] Camera cam;
        [SerializeField] GameObject tribunalPanel;
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] GameObject victoryPanel;
        [SerializeField] Text tribunalLine;
        [SerializeField, TextArea] string[] lines;
        // O clipe é o dono da duração da morte; copiar o número aqui deixaria os dois divergirem.
        [SerializeField] AnimationClip playerDeathClip;

        Rigidbody2D playerBody;
        int lineIndex;
        int roomIndex = -1;

        void Awake()
        {
            playerBody = player.GetComponent<Rigidbody2D>();
            player.Died += OnPlayerDied;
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
            tribunalPanel.SetActive(true);
            tribunalLine.text = lines[lineIndex];
        }

        public void AdvanceDialogue()
        {
            lineIndex++;
            if (lineIndex < lines.Length)
            {
                tribunalLine.text = lines[lineIndex];
                return;
            }

            tribunalPanel.SetActive(false);
            NextRoom();
        }

        public void ShowVictory()
        {
            player.enabled = false;
            victoryPanel.SetActive(true);
        }

        void NextRoom()
        {
            if (roomIndex >= 0)
                rooms[roomIndex].gameObject.SetActive(false);

            roomIndex++;
            if (roomIndex >= rooms.Length)
                return;

            var room = rooms[roomIndex];
            // O ninja liga antes da sala: o Awake dos monges procura o ninja no instante em que a sala ativa.
            player.enabled = true;
            // Pelo Rigidbody2D, e não pelo transform, para a física não devolver o ninja à posição antiga.
            playerBody.position = room.EntryPoint.position;
            playerBody.linearVelocity = Vector2.zero;
            var center = room.transform.position;
            cam.transform.position = new Vector3(center.x, center.y, cam.transform.position.z);
            room.gameObject.SetActive(true);
        }

        void OnPlayerDied() => StartCoroutine(ShowGameOverAfterDeath());

        IEnumerator ShowGameOverAfterDeath()
        {
            yield return new WaitForSeconds(playerDeathClip.length);
            gameOverPanel.SetActive(true);
        }
    }
}
