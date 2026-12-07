using System.Linq;
using UnityEngine;

namespace Game.Runtime
{
    // Um NPC do santuário que fala com o E (design, seção 3): as falas do asset na caixa de diálogo, com o ninja
    // parado até a última acabar. O mais perto e o ícone do E são os do Interactable.
    public class NpcTalk : Interactable
    {
        [SerializeField] NpcLines lines;

        DialogBox dialog;
        PlayerController listener;

        public override bool CanInteract => lines != null && listener == null;

        public override void Interact(PlayerController player)
        {
            // A caixa é da cena e o NPC vem no prefab da sala: achada na hora; fechada, ela fica inativa.
            if (dialog == null)
                dialog = FindAnyObjectByType<DialogBox>(FindObjectsInactive.Include);
            if (dialog == null || dialog.IsOpen)
                return;

            listener = player;
            player.enabled = false;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            dialog.Finished += OnFinished;
            dialog.Begin(lines.lines.Select(text => new DialogLine(Speaker.Npc, text)).ToList(), lines.displayName, lines.portrait);
        }

        void OnFinished()
        {
            dialog.Finished -= OnFinished;
            // Outro ouvinte do mesmo Finished pode ter trocado de sala e desligado o NPC, que já soltou o ninja.
            if (listener == null)
                return;
            listener.enabled = true;
            listener = null;
        }

        // A sala some no meio da fala: o ninja não pode ficar preso parado.
        protected override void OnDisable()
        {
            base.OnDisable();
            if (listener == null)
                return;
            dialog.Finished -= OnFinished;
            dialog.Close();
            listener.enabled = true;
            listener = null;
        }
    }
}
