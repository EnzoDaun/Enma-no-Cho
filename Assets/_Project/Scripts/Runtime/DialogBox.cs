using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Npc é quem abriu a conversa pelo E (santuário): o nome e o retrato vêm do asset dele, no Begin.
    public enum Speaker { Enma, Shinobi, Npc }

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
        string npcName;
        Sprite npcPortrait;

        // Lidos pelo Enma do tribunal (EnmaPresence), que gesticula só enquanto a fala dele entra.
        public bool IsOpen => typewriter != null;
        public bool EnmaSpeaks => IsOpen && lines[lineIndex].speaker == Speaker.Enma;
        public bool TextFinished => !IsOpen || typewriter.IsFinished;

        public void Begin(IList<DialogLine> lines) => Begin(lines, null, null);

        // A conversa com um NPC: as falas Speaker.Npc saem com este nome e este retrato.
        public void Begin(IList<DialogLine> lines, string npcName, Sprite npcPortrait)
        {
            this.lines = lines;
            this.npcName = npcName;
            this.npcPortrait = npcPortrait;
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
            switch (line.speaker)
            {
                case Speaker.Enma:
                    speakerLabel.text = enmaName;
                    portrait.sprite = enmaPortrait;
                    break;
                case Speaker.Npc:
                    speakerLabel.text = npcName;
                    portrait.sprite = npcPortrait;
                    break;
                default:
                    speakerLabel.text = RunProgress.PlayerName;
                    portrait.sprite = shinobiPortrait;
                    break;
            }
            typewriter = new Typewriter(line.text.Replace(NameToken, RunProgress.PlayerName), charactersPerSecond);
            body.text = "";
            moreArrow.SetActive(false);
        }
    }
}
