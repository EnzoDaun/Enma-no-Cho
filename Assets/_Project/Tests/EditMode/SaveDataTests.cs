using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class SaveDataTests
    {
        // A fonte do jogo, simplificada como no PlayerNameTests: "@" não tem desenho.
        static bool Drawable(char c) => char.IsLetterOrDigit(c) || c == ' ';

        // Os nomes dos assets do jogo, como o SaveFile monta.
        static readonly SaveCatalog Known = new SaveCatalog(
            new[] { "Katana", "Lance", "Sai", "Odachi", "Kusarigama" },
            new[] { "Bandana", "Tabi", "PrayerBeads", "OniMask" },
            new[] { "LifeAmulet", "KiAmulet" },
            new[] { "Raiton", "Futon" },
            new[] { "Shuriken", "Raiton" });

        static SaveData Load(string json) => SaveData.Load(json, JsonUtility.FromJson<SaveData>, Drawable, Known);

        // Grava pelo mesmo JsonUtility do jogo e lê de volta; um save válido nunca pode virar "sem save".
        static SaveData RoundTrip(SaveData saved)
        {
            var loaded = Load(JsonUtility.ToJson(saved));
            Assert.IsNotNull(loaded, "um save válido deveria carregar");
            return loaded;
        }

        static SaveData Valid() => new SaveData
        {
            name = "Kenji",
            weapon = "Odachi",
            weaponLevel = 1,
            coins = 17,
            equipment = new[] { "Tabi", "OniMask" },
            amulets = new[] { "LifeAmulet", "KiAmulet" },
            powers = new[] { "Raiton", "Futon" },
            attackPower = "Raiton",
            world = 2,
        };

        [Test]
        public void WhatIsSaved_ComesBackTheSame()
        {
            var loaded = RoundTrip(Valid());
            Assert.AreEqual("Kenji", loaded.name, "o nome deveria voltar igual");
            Assert.AreEqual("Odachi", loaded.weapon, "a arma deveria voltar igual");
            Assert.AreEqual(1, loaded.weaponLevel, "o nível no ferreiro deveria voltar igual");
            Assert.AreEqual(17, loaded.coins, "as moedas deveriam voltar iguais");
            CollectionAssert.AreEqual(new[] { "Tabi", "OniMask" }, loaded.equipment, "os equipáveis deveriam voltar iguais, na mesma ordem");
            CollectionAssert.AreEqual(new[] { "LifeAmulet", "KiAmulet" }, loaded.amulets, "os amuletos deveriam voltar iguais");
            CollectionAssert.AreEqual(new[] { "Raiton", "Futon" }, loaded.powers, "os poderes aprendidos deveriam voltar iguais");
            Assert.AreEqual("Raiton", loaded.attackPower, "o poder de ataque escolhido deveria voltar igual");
            Assert.AreEqual(2, loaded.world, "o mundo deveria voltar igual");
        }

        [Test]
        public void BrokenOrEmptyFile_IsNoSave_WithoutException()
        {
            Assert.IsNull(Load("{\"name\": \"Ken"), "JSON cortado no meio deveria virar sem save");
            Assert.IsNull(Load("não é json"), "texto qualquer deveria virar sem save");
            Assert.IsNull(Load(""), "arquivo vazio deveria virar sem save");
            Assert.IsNull(Load(null), "sem arquivo deveria virar sem save");
        }

        [Test]
        public void WeaponLevelOutOfRange_GoesToTheNearestEnd()
        {
            var high = Valid(); high.weaponLevel = 7;
            var low = Valid(); low.weaponLevel = -1;
            Assert.AreEqual(2, RoundTrip(high).weaponLevel, "o ferreiro vai até 2 níveis");
            Assert.AreEqual(0, RoundTrip(low).weaponLevel, "nível negativo deveria virar 0");
        }

        [Test]
        public void NegativeCoins_BecomeZero()
        {
            var data = Valid(); data.coins = -5;
            Assert.AreEqual(0, RoundTrip(data).coins, "moeda negativa deveria virar 0");
        }

        [Test]
        public void WorldOutOfRange_GoesToTheNearestEnd()
        {
            var high = Valid(); high.world = 9;
            var low = Valid(); low.world = 0;
            Assert.AreEqual(3, RoundTrip(high).world, "só há 3 mundos");
            Assert.AreEqual(1, RoundTrip(low).world, "o primeiro mundo é o 1");
        }

        [Test]
        public void UnknownWeapon_BecomesKatana()
        {
            var data = Valid(); data.weapon = "Martelo";
            Assert.AreEqual("Katana", RoundTrip(data).weapon, "arma desconhecida deixaria o ninja sem arma");
        }

        [Test]
        public void UnknownOrRepeatedItems_AreDropped_AndAtMostTwoEquipped()
        {
            var data = Valid();
            data.equipment = new[] { "Bandana", "Bandana", "Nada", "LifeAmulet", "Tabi", "OniMask" };
            data.amulets = new[] { "LifeAmulet", "LifeAmulet", "Bandana" };
            var loaded = RoundTrip(data);
            CollectionAssert.AreEqual(new[] { "Bandana", "Tabi" }, loaded.equipment,
                "repetido, desconhecido e amuleto num espaço saem, e cabem só 2 equipáveis");
            CollectionAssert.AreEqual(new[] { "LifeAmulet" }, loaded.amulets,
                "cada amuleto soma uma vez, e equipável não é amuleto");
        }

        [Test]
        public void UnknownPowerIsDropped_AndUnlearnedAttackPowerGoesBackToShuriken()
        {
            var unknown = Valid();
            unknown.powers = new[] { "Raiton", "Raiton", "Katon" };
            CollectionAssert.AreEqual(new[] { "Raiton" }, RoundTrip(unknown).powers, "poder repetido ou desconhecido sai");

            var unlearned = Valid();
            unlearned.powers = new[] { "Futon" };
            Assert.AreEqual("Shuriken", RoundTrip(unlearned).attackPower, "o Raiton não aprendido volta ao shuriken");

            var evade = Valid();
            evade.attackPower = "Futon";
            Assert.AreEqual("Shuriken", RoundTrip(evade).attackPower, "o Fūton é de esquiva e não vai no botão de ataque");
        }

        [Test]
        public void Name_GoesThroughTheNameFieldFilter()
        {
            var data = Valid(); data.name = "  Ke@nji  ";
            Assert.AreEqual("Kenji", RoundTrip(data).name, "o nome carregado passa pelo mesmo filtro do campo do nome");
        }
    }
}
