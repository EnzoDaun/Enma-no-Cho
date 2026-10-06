using UnityEngine;

namespace Game.Runtime
{
    // Quem tem vida para mostrar numa barra: o monge e, depois, o atirador e o tanque.
    public interface IHealthView
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
    }

    // Barrinha leve sobre o inimigo (design, seção 4). Só aparece depois do primeiro dano:
    // com a sala cheia de barras cheias a tela ficaria poluída sem dizer nada.
    public class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] SpriteRenderer under;
        // O sprite do preenchimento tem o pivô na esquerda: a escala em x encolhe a barra para a esquerda.
        [SerializeField] SpriteRenderer fill;

        IHealthView source;
        Behaviour sourceBehaviour;

        void Awake()
        {
            source = GetComponentInParent<IHealthView>();
            sourceBehaviour = source as Behaviour;
            SetVisible(false);
        }

        void LateUpdate()
        {
            // Desligado no Awake, o inimigo não tem vida para ler.
            if (source == null || sourceBehaviour == null || !sourceBehaviour.isActiveAndEnabled)
            {
                SetVisible(false);
                return;
            }

            int max = source.MaxHealth;
            int current = source.CurrentHealth;
            bool show = current > 0 && current < max;
            SetVisible(show);
            if (show)
                fill.transform.localScale = new Vector3((float)current / max, 1f, 1f);
        }

        void SetVisible(bool visible)
        {
            under.enabled = visible;
            fill.enabled = visible;
        }
    }
}
