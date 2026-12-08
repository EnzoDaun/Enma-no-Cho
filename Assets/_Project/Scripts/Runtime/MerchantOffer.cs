using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // A venda do tanuki (design, seções 3 e 4): depois das falas, oferece o item do mundo, e só "Comprar" gasta as
    // moedas; o item cai no chão, na frente dele, como o do baú. Os preços são os da seção 5.
    public class MerchantOffer : MonoBehaviour, INpcOffer
    {
        [SerializeField] ItemStats prayerBeads;
        [SerializeField] ItemStats oniMask;
        [SerializeField] int priceWorld2 = 15;
        [SerializeField] int priceWorld3 = 20;
        [SerializeField] ItemPickup itemPrefab;
        // Na frente do tanuki, no caminho de pedra: atrás dele fica a barraca.
        [SerializeField] Vector2 dropOffset = new Vector2(0f, -1f);
        [SerializeField, TextArea] string offer = "{0}? Para você, só {1} moedas!";
        [SerializeField] string buyOption = "Comprar ({0} moedas)";
        [SerializeField] string declineOption = "Agora não";
        [SerializeField, TextArea] string sold = "Negócio fechado! Está aí no chão.";
        [SerializeField, TextArea] string refused = "Sem moedas, sem negócio.";
        [SerializeField, TextArea] string nothing = "Hoje não tenho nada para você.";
        // Vendido, fica no chão até o ninja pegar: sem isto ele venderia de novo o que ainda não está no espaço.
        bool soldHere;

        public void Offer(PlayerController player, DialogBox dialog, NpcLines lines, Action done)
        {
            int world = WorldProgress.Current(RunProgress.Defeated(Guardian.Fujin), RunProgress.Defeated(Guardian.Raijin)) + 1;
            var stock = soldHere ? MerchantItem.None : MerchantStock.For(world, Has(player, prayerBeads), Has(player, oniMask));
            if (stock == MerchantItem.None)
            {
                BlacksmithForge.Say(dialog, lines, nothing, done);
                return;
            }
            var item = stock == MerchantItem.PrayerBeads ? prayerBeads : oniMask;
            int price = world >= 3 ? priceWorld3 : priceWorld2;
            var question = new DialogLine(Speaker.Npc, string.Format(offer, item.displayName, price));
            var choices = new[] { string.Format(buyOption, price), declineOption };
            dialog.Ask(question, lines.DisplayName, lines.Portrait, choices, choice =>
            {
                if (choice != 0)
                {
                    done();
                    return;
                }
                if (!player.Wallet.TrySpend(price))
                {
                    BlacksmithForge.Say(dialog, lines, refused, done);
                    return;
                }
                soldHere = true;
                Instantiate(itemPrefab, (Vector2)transform.position + dropOffset, Quaternion.identity, transform.parent).Show(item);
                BlacksmithForge.Say(dialog, lines, sold, done);
            });
        }

        static bool Has(PlayerController player, ItemStats item)
        {
            for (int slot = 0; slot < player.Equipment.Capacity; slot++)
                if (player.Equipment[slot] == item)
                    return true;
            return false;
        }
    }
}
