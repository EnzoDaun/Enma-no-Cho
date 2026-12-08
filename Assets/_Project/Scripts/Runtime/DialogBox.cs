using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;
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
    // A pergunta (Ask) é uma fala com duas opções embaixo, que o ferreiro e o mestre usam: escolher por um
    // clique solto no fundo gastaria as moedas sem querer, e por isso só o clique na opção, ou o E, responde.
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
        [Header("Pergunta")]
        // As opções ficam na caixa, embaixo da fala; cada uma tem um Button, ligado aqui no Awake.
        [SerializeField] Text[] options;
        [SerializeField] Color chosenOption = new Color(0.16f, 0.12f, 0.2f, 1f);
        [SerializeField] Color otherOption = new Color(0.16f, 0.12f, 0.2f, 0.4f);

        Typewriter typewriter;
        IList<DialogLine> lines;
        int lineIndex;
        string npcName;
        Sprite npcPortrait;
        Action<int> answered;
        int choice;
        // A resposta do E sai no quadro seguinte: no mesmo quadro, o ninja religado leria o mesmo E e abriria a
        // conversa de novo.
        int pendingAnswer = -1;

        // Lidos pelo Enma do tribunal (EnmaPresence), que gesticula só enquanto a fala dele entra.
        public bool IsOpen => typewriter != null;
        public bool EnmaSpeaks => IsOpen && lines[lineIndex].speaker == Speaker.Enma;
        public bool TextFinished => !IsOpen || typewriter.IsFinished;
        public bool Asking => answered != null;
        // Lido pela prova em Play: a opção marcada agora.
        public int Choice => choice;

        void Awake()
        {
            for (int i = 0; i < options.Length; i++)
            {
                int index = i;
                options[i].GetComponent<Button>().onClick.AddListener(() => Choose(index));
            }
        }

        public void Begin(IList<DialogLine> lines) => Begin(lines, null, null);

        // A conversa com um NPC: as falas Speaker.Npc saem com este nome e este retrato.
        public void Begin(IList<DialogLine> lines, string npcName, Sprite npcPortrait)
        {
            this.lines = lines;
            this.npcName = npcName;
            this.npcPortrait = npcPortrait;
            gameObject.SetActive(true);
            answered = null;
            pendingAnswer = -1;
            ShowOptions(false);
            lineIndex = 0;
            StartLine();
        }

        // Uma fala com as opções embaixo; elas aparecem quando a fala termina de entrar. answered recebe o índice da
        // opção, com a caixa já fechada, e pode abrir a fala seguinte.
        public void Ask(DialogLine question, string npcName, Sprite npcPortrait, IList<string> choices, Action<int> answered)
        {
            Begin(new[] { question }, npcName, npcPortrait);
            for (int i = 0; i < options.Length; i++)
                options[i].text = i < choices.Count ? choices[i] : "";
            this.answered = answered;
            choice = 0;
        }

        // Ligado ao Button de cada opção; também é a resposta do E e da prova em Play.
        public void Choose(int index)
        {
            if (Asking && typewriter.IsFinished)
                pendingAnswer = index;
        }

        // Fecha sem disparar Finished: quem pula a abertura não quer que a fala seguinte comece.
        public void Close()
        {
            typewriter = null;
            answered = null;
            pendingAnswer = -1;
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
            // Com a pergunta na tela, o clique no fundo não responde: só o da opção.
            if (Asking)
                return;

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
            if (pendingAnswer >= 0)
            {
                Answer();
                return;
            }

            typewriter.Advance(Time.deltaTime);
            body.text = typewriter.Visible;
            moreArrow.SetActive(!Asking && typewriter.IsFinished && Mathf.Repeat(Time.unscaledTime, arrowBlinkInterval * 2f) < arrowBlinkInterval);
            if (Asking && typewriter.IsFinished)
                UpdateQuestion();
        }

        void UpdateQuestion()
        {
            ShowOptions(true);
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                    choice = (choice + options.Length - 1) % options.Length;
                if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                    choice = (choice + 1) % options.Length;
                if (keyboard.eKey.wasPressedThisFrame)
                    Choose(choice);
            }
            for (int i = 0; i < options.Length; i++)
                options[i].color = i == choice ? chosenOption : otherOption;
        }

        void Answer()
        {
            var callback = answered;
            int index = pendingAnswer;
            answered = null;
            pendingAnswer = -1;
            typewriter = null;
            ShowOptions(false);
            gameObject.SetActive(false);
            callback(index);
        }

        void ShowOptions(bool show)
        {
            foreach (var option in options)
                option.gameObject.SetActive(show);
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
