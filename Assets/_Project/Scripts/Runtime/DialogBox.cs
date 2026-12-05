using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public enum Speaker { Enma, Shinobi }

    // Uma fala e quem a diz; {nome} é trocado pelo nome do jogador quando a fala começa.
    [Serializable]
    public struct DialogLine
    {
        public Speaker speaker;
        [TextArea] public string text;

        public DialogLine(Speaker speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }

    // Caixa de diálogo (design, seção 3): o texto entra letra a letra, um clique completa
    // a fala e o seguinte avança; a seta pisca quando a fala terminou e há o que fazer com o clique.
    public class DialogBox : MonoBehaviour
    {
        public const string NameToken = "{nome}";

        public event Action Finished;

        [SerializeField] Text speakerLabel;
        [SerializeField] Text body;
        [SerializeField] Image portrait;
        [SerializeField] GameObject moreArrow;
        [SerializeField] string enmaName = "Enma";
        [SerializeField] Sprite enmaPortrait;
        [SerializeField] Sprite shinobiPortrait;
        [SerializeField] float charactersPerSecond = 30f;
        [SerializeField] float arrowBlinkInterval = 0.4f;

        Typewriter typewriter;
        IList<DialogLine> lines;
        int lineIndex;

        // Lidos pelo Enma do tribunal (EnmaPresence), que gesticula só enquanto a fala dele entra.
        public bool IsOpen => typewriter != null;
        public bool EnmaSpeaks => IsOpen && lines[lineIndex].speaker == Speaker.Enma;
        public bool TextFinished => !IsOpen || typewriter.IsFinished;

        public void Begin(IList<DialogLine> lines)
        {
            this.lines = lines;
            gameObject.SetActive(true);
            lineIndex = 0;
            StartLine();
        }

        // Fecha sem disparar Finished: quem pula a abertura não quer que a fala seguinte comece.
        public void Close()
        {
            typewriter = null;
            gameObject.SetActive(false);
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
            if (lineIndex < lines.Count)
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
            var line = lines[lineIndex];
            bool enma = line.speaker == Speaker.Enma;
            speakerLabel.text = enma ? enmaName : RunProgress.PlayerName;
            portrait.sprite = enma ? enmaPortrait : shinobiPortrait;
            typewriter = new Typewriter(line.text.Replace(NameToken, RunProgress.PlayerName), charactersPerSecond);
            body.text = "";
            moreArrow.SetActive(false);
        }
    }
}
