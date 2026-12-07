using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O mestre do santuário (design, seção 4): depois das falas, ensina um poder por conversa, o do guardião que caiu,
    // e, com o Raiton aprendido, pergunta qual poder vai no botão direito. Só ele troca: no meio da luta não há troca.
    // As falas não escrevem o nome do vento, porque a fonte não tem o "ū".
    public class MasterTeaching : MonoBehaviour, INpcOffer
    {
        [SerializeField, TextArea] string futonTaught = "O vento que te empurrou agora te obedece. Respire.";
        [SerializeField, TextArea] string raitonTaught = "O trovão que te caçou agora cai onde você mandar.";
        [SerializeField, TextArea] string question = "Qual poder vai na sua mão?";
        [SerializeField] string raitonOption = "Raiton";
        [SerializeField] string shurikenOption = "Shuriken";

        public void Offer(PlayerController player, DialogBox dialog, NpcLines lines, Action done)
        {
            var powers = RunProgress.Powers;
            var lesson = powers.NextLesson(RunProgress.Defeated(Guardian.Fujin), RunProgress.Defeated(Guardian.Raijin));
            if (lesson == PowerLesson.None)
            {
                AskPower(dialog, lines, done);
                return;
            }
            powers.Learn(lesson);
            Say(dialog, lines, lesson == PowerLesson.Futon ? futonTaught : raitonTaught, () => AskPower(dialog, lines, done));
        }

        // Ensinar não troca o botão direito: a troca é sempre uma escolha, e sem o Raiton não há o que escolher.
        void AskPower(DialogBox dialog, NpcLines lines, Action done)
        {
            var powers = RunProgress.Powers;
            if (!powers.RaitonKnown)
            {
                done();
                return;
            }
            var choices = new[] { raitonOption, shurikenOption };
            dialog.Ask(new DialogLine(Speaker.Npc, question), lines.DisplayName, lines.Portrait, choices, choice =>
            {
                powers.TryChoose(choice == 0 ? AttackPower.Raiton : AttackPower.Shuriken);
                done();
            });
        }

        static void Say(DialogBox dialog, NpcLines lines, string text, Action next)
        {
            Action finished = null;
            finished = () =>
            {
                dialog.Finished -= finished;
                next();
            };
            dialog.Finished += finished;
            dialog.Begin(new[] { new DialogLine(Speaker.Npc, text) }, lines.DisplayName, lines.Portrait);
        }
    }
}
