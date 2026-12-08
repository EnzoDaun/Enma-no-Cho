using UnityEngine;

namespace Game.Runtime
{
    // O NPC que fala com o E (design, seções 3 e 4). O ninja fica desligado enquanto a caixa está aberta: o clique que
    // avança a fala é o mesmo botão do ataque, e ligado ele atacaria a cada fala.
    public class NpcTalk : Interactable
    {
        [SerializeField] NpcLines lines;

        DialogBox dialog;
        PlayerController listener;

        // Lido pelo teste que barra o NPC sem fala: o prefab é recriado pelo importador quando a arte muda.
        public NpcLines Lines => lines;

        public override bool CanInteract => lines != null && dialog != null && !dialog.IsOpen;

        void Awake()
        {
            // A caixa fica desligada entre as conversas, e por isso a busca inclui os objetos inativos.
            dialog = FindAnyObjectByType<DialogBox>(FindObjectsInactive.Include);
            if (dialog == null)
                Debug.LogWarning("NpcTalk: a cena não tem DialogBox; o NPC não fala.", this);
        }

        public override void Interact(PlayerController player)
        {
            listener = player;
            player.enabled = false;
            dialog.Finished += OnFinished;
            dialog.Begin(lines.AsDialog(), lines.DisplayName, lines.Portrait);
        }

        // Depois das falas, o NPC que tem o que oferecer (o ferreiro, o mestre) pergunta; o ninja só volta no fim.
        void OnFinished()
        {
            dialog.Finished -= OnFinished;
            var offer = GetComponent<INpcOffer>();
            if (offer != null)
                offer.Offer(listener, dialog, lines, EndTalk);
            else
                EndTalk();
        }

        void EndTalk()
        {
            listener.enabled = true;
            listener = null;
        }
    }
}
