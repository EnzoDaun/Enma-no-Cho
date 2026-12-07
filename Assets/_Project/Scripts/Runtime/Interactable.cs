using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // O que o E aciona (design, seção 4): baú, arma no chão e, depois, ferreiro, NPC e santuário.
    // Uma regra só: vale o mais perto do ninja dentro do alcance (PlayerStats.interactRange). Sem ela, um
    // baú encostado na arma que saiu dele deixaria o E escolher ao acaso.
    public abstract class Interactable : MonoBehaviour
    {
        static readonly List<Interactable> active = new List<Interactable>();

        // O ícone do E em cima do objeto: aparece só no que o E acionaria agora.
        [SerializeField] SpriteRenderer prompt;

        public static Interactable Focused { get; private set; }
        // O ícone só vale no quadro em que o ninja perguntou: comendo, morto ou na passagem ele não pergunta,
        // e um ícone guardado de antes ficaria aceso sobre um baú que o E não abre.
        static int focusedFrame = -1;
        // O lugar do ícone em cima do objeto, guardado ao ligar: o HUD o leva para o lado quando ali ele ficaria
        // embaixo do HUD (NI-08), e precisa saber onde era o de cima para tentar de novo.
        Vector3 promptHome;
        bool promptHomeKnown;

        public SpriteRenderer Prompt => prompt;
        public Vector3 PromptHome => promptHome;

        // O que o E acionaria neste quadro; null quando o ninja não perguntou (comendo, morto, na passagem).
        public static Interactable FocusedNow => focusedFrame == Time.frameCount ? Focused : null;

        public virtual bool CanInteract => true;

        public abstract void Interact(PlayerController player);

        // Chamado pelo ninja a cada quadro; null apaga o ícone de todos.
        public static Interactable Focus(Vector2 from, float range)
        {
            Interactable nearest = null;
            float best = range * range;
            foreach (var candidate in active)
            {
                if (!candidate.CanInteract)
                    continue;
                float distance = ((Vector2)candidate.transform.position - from).sqrMagnitude;
                if (distance <= best)
                {
                    best = distance;
                    nearest = candidate;
                }
            }
            Focused = nearest;
            focusedFrame = Time.frameCount;
            return nearest;
        }

        protected virtual void OnEnable()
        {
            active.Add(this);
            if (prompt != null && !promptHomeKnown)
            {
                promptHome = prompt.transform.localPosition;
                promptHomeKnown = true;
            }
        }

        protected virtual void OnDisable()
        {
            active.Remove(this);
            if (Focused == this)
                Focused = null;
        }

        protected virtual void LateUpdate()
        {
            if (prompt != null)
                prompt.enabled = Focused == this && focusedFrame == Time.frameCount;
        }
    }
}
