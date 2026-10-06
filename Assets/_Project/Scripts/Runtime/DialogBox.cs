using System;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Caixa de diálogo do tribunal (design, seção 3): o texto entra letra a letra, um clique completa
    // a fala e o seguinte avança; a seta pisca quando a fala terminou e há o que fazer com o clique.
    public class DialogBox : MonoBehaviour
    {
        public event Action Finished;

        [SerializeField] Text speakerLabel;
        [SerializeField] Text body;
        [SerializeField] Image portrait;
        [SerializeField] GameObject moreArrow;
        [SerializeField] string speakerName = "Enma";
        [SerializeField] Sprite speakerPortrait;
        [SerializeField] float charactersPerSecond = 30f;
        [SerializeField] float arrowBlinkInterval = 0.4f;

        Typewriter typewriter;
        string[] lines;
        int lineIndex;

        // As falas vêm de quem abre a caixa: o tribunal escolhe entre abertura e renascimento.
        public void Begin(string[] lines)
        {
            this.lines = lines;
            gameObject.SetActive(true);
            speakerLabel.text = speakerName;
            portrait.sprite = speakerPortrait;
            lineIndex = 0;
            StartLine();
        }

        public void Click()
        {
            if (typewriter == null)
                return;

            if (!typewriter.IsFinished)
            {
                typewriter.Complete();
                body.text = typewriter.Visible;
                return;
            }

            lineIndex++;
            if (lineIndex < lines.Length)
            {
                StartLine();
                return;
            }

            typewriter = null;
            gameObject.SetActive(false);
            Finished?.Invoke();
        }

        void Update()
        {
            if (typewriter == null)
                return;

            typewriter.Advance(Time.deltaTime);
            body.text = typewriter.Visible;
            moreArrow.SetActive(typewriter.IsFinished && Mathf.Repeat(Time.unscaledTime, arrowBlinkInterval * 2f) < arrowBlinkInterval);
        }

        void StartLine()
        {
            typewriter = new Typewriter(lines[lineIndex], charactersPerSecond);
            body.text = "";
            moreArrow.SetActive(false);
        }
    }
}
