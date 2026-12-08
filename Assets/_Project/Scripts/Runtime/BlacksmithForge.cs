using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // A forja do ferreiro (design, seção 5): ele pergunta se forja a arma da mão, e só a resposta "Forjar" gasta as
    // moedas. O preço e o máximo vêm do PlayerStats, o dono dos números; {0} nas falas é o preço.
    public class BlacksmithForge : MonoBehaviour, INpcOffer
    {
        // Uma oferta e uma entrega por nível da arma antes de forjar (+0, +1). Os valores iniciais são as falas do jogo:
        // a reimportação da arte recria o prefab, e ele volta com elas. Cada oferta cabe numa linha da caixa (240 px);
        // com duas, ela cobriria a primeira opção.
        [SerializeField, TextArea] string[] offers =
        {
            "Ferro fraco. Como você. Me dê {0} moedas.",
            "Melhorou. Você, não. Mais {0} moedas.",
        };
        [SerializeField] string forgeOption = "Forjar ({0} moedas)";
        [SerializeField] string declineOption = "Agora não";
        [SerializeField, TextArea] string[] deliveries =
        {
            "Agora corta. Não a desonre.",
            "Mais que isso, só o kanabō do Oni. Vá.",
        };
        [SerializeField, TextArea] string refused = "Sem moedas, sem ferro.";
        [SerializeField, TextArea] string maxed = "Esse ferro já deu tudo o que tinha.";

        public void Offer(PlayerController player, DialogBox dialog, NpcLines lines, Action done)
        {
            var forge = player.Forge;
            if (forge.Level(player.Weapon) >= forge.MaxLevel)
            {
                Say(dialog, lines, maxed, done);
                return;
            }
            int level = forge.Level(player.Weapon);
            var question = new DialogLine(Speaker.Npc, string.Format(LinePerLevel.Pick(offers, level), forge.Cost));
            var choices = new[] { string.Format(forgeOption, forge.Cost), declineOption };
            dialog.Ask(question, lines.DisplayName, lines.Portrait, choices, choice =>
            {
                if (choice != 0)
                {
                    done();
                    return;
                }
                bool forged = forge.TryForge(player.Weapon, player.Wallet);
                Say(dialog, lines, forged ? LinePerLevel.Pick(deliveries, level) : refused, done);
            });
        }

        // Uma fala do NPC e, no fim dela, done; o mercador também fecha a venda assim.
        internal static void Say(DialogBox dialog, NpcLines lines, string text, Action done)
        {
            Action finished = null;
            finished = () =>
            {
                dialog.Finished -= finished;
                done();
            };
            dialog.Finished += finished;
            dialog.Begin(new[] { new DialogLine(Speaker.Npc, text) }, lines.DisplayName, lines.Portrait);
        }
    }
}
