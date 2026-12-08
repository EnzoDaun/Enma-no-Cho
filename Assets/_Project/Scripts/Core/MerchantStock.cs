namespace Game.Core
{
    public enum MerchantItem { None, PrayerBeads, OniMask }

    // O que o tanuki vende no santuário (design, seção 4, "Como se ganha cada coisa"): nada antes do Fujin; depois
    // dele, as Contas de Oração; antes do Mundo 3, a que faltar entre as Contas e a Máscara de Oni. Sem as duas, as
    // Contas vêm primeiro: a Máscara ainda sai do baú do Mundo 3.
    public static class MerchantStock
    {
        // world contado de 1, como o save.
        public static MerchantItem For(int world, bool hasBeads, bool hasMask)
        {
            if (world < 2)
                return MerchantItem.None;
            if (!hasBeads)
                return MerchantItem.PrayerBeads;
            return world >= 3 && !hasMask ? MerchantItem.OniMask : MerchantItem.None;
        }
    }
}
