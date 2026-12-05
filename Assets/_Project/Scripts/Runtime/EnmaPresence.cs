using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O Enma sentado à mesa do tribunal (design, seção 7, item 3): o falando enquanto a fala dele entra, e o parado
    // nas outras horas. Troca o clipe só quando o falando liga ou desliga: tocando o parado a cada quadro, apagaria os
    // olhos fechados que a abertura põe antes da primeira fala (NI-05).
    [RequireComponent(typeof(Animator))]
    public class EnmaPresence : MonoBehaviour
    {
        [SerializeField] string idleState = "idle";
        [SerializeField] string talkState = "talk";

        Animator animator;
        DialogBox dialog;
        bool talking;

        void Awake()
        {
            animator = GetComponent<Animator>();
            // A caixa fica desligada entre as falas, e por isso a busca inclui os objetos inativos.
            dialog = FindAnyObjectByType<DialogBox>(FindObjectsInactive.Include);
            if (dialog == null)
                Debug.LogWarning("EnmaPresence: a cena não tem DialogBox; o Enma fica só no parado.", this);
        }

        // A sala desligada volta com o Animator no parado; o falando começa desligado junto com ela.
        void OnEnable() => talking = false;

        void Update()
        {
            if (dialog == null)
                return;
            bool now = EnmaPose.Talking(dialog.IsOpen, dialog.EnmaSpeaks, dialog.TextFinished);
            if (now == talking)
                return;
            talking = now;
            animator.Play(now ? talkState : idleState, 0, 0f);
        }
    }
}
