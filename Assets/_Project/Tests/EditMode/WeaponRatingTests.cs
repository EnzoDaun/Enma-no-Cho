using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WeaponRatingTests
    {
        // Uma arma em arco com valores do meio de cada faixa; cada teste muda só o número que confere.
        static WeaponScores Arc(int damage = 3, float reach = 1.4f, float cooldown = 0.25f, float arc = 105f) =>
            WeaponRating.Rate(damage, reach, cooldown, false, arc);

        [Test]
        public void EndsOfEachRange_GiveOneAndFive()
        {
            Assert.AreEqual(1, Arc(reach: 0.8f).Reach, "alcance 0,8 é a ponta de baixo");
            Assert.AreEqual(5, Arc(reach: 2.0f).Reach, "alcance 2,0 é a ponta de cima");
            Assert.AreEqual(1, Arc(cooldown: 0.5f).Speed, "2 golpes/s é a ponta de baixo da velocidade");
            Assert.AreEqual(5, Arc(cooldown: 1f / 6f).Speed, "6 golpes/s é a ponta de cima da velocidade");
            Assert.AreEqual(1, Arc(arc: 30f).Area, "arco de 30° é a ponta de baixo da área");
            Assert.AreEqual(5, Arc(arc: 180f).Area, "arco de 180° é a ponta de cima da área");
            Assert.AreEqual(1, Arc(damage: 1).Damage, "dano 1 vale 1");
            Assert.AreEqual(5, Arc(damage: 5).Damage, "dano 5 vale 5");
        }

        [Test]
        public void OutsideTheRanges_StaysBetweenOneAndFive()
        {
            Assert.AreEqual(1, Arc(reach: 0.5f).Reach, "alcance abaixo da faixa não passa de 1");
            Assert.AreEqual(5, Arc(reach: 3f).Reach, "alcance acima da faixa não passa de 5");
            Assert.AreEqual(1, Arc(cooldown: 1f).Speed, "1 golpe/s não fica abaixo de 1");
            Assert.AreEqual(5, Arc(cooldown: 0.1f).Speed, "10 golpes/s não passa de 5");
            Assert.AreEqual(1, Arc(arc: 10f).Area, "arco de 10° não fica abaixo de 1");
            Assert.AreEqual(5, Arc(arc: 360f).Area, "arco de 360° não passa de 5");
            Assert.AreEqual(5, Arc(damage: 7).Damage, "dano 7 (arma com ferreiro) não passa de 5");
        }

        [Test]
        public void ExactlyHalf_RoundsUp()
        {
            // 86,25° dá 2,5 exato: o Math.Round padrão arredonda para o par e devolveria 2.
            Assert.AreEqual(3, Arc(arc: 86.25f).Area, "2,5 deveria subir para 3");
            Assert.AreEqual(4, Arc(arc: 123.75f).Area, "3,5 deveria subir para 4");
        }

        [Test]
        public void Strip_IsOneOfArea_WhateverTheArc()
        {
            Assert.AreEqual(1, WeaponRating.Rate(2, 2f, 0.5f, true, 180f).Area, "a faixa da lança vale 1 de área, mesmo com arco gravado");
        }

        [Test]
        public void TheThreeWeapons_GiveTheScoresOfTheDesign()
        {
            AssertScores(WeaponRating.Rate(1, 1.2f, 0.25f, false, 120f), 1, 2, 3, 3, "katana");
            AssertScores(WeaponRating.Rate(2, 2.0f, 0.5f, true, 50f), 2, 5, 1, 1, "lança");
            AssertScores(WeaponRating.Rate(1, 0.9f, 0.18f, false, 160f), 1, 1, 5, 4, "sai");
        }

        [Test]
        public void Difference_ListsOnlyWhatChanges_WithTheSign()
        {
            var katana = WeaponRating.Rate(1, 1.2f, 0.25f, false, 120f);
            var sai = WeaponRating.Rate(1, 0.9f, 0.18f, false, 160f);

            var changes = WeaponRating.Difference(katana, sai);

            Assert.AreEqual(3, changes.Count, "o dano é igual e não deveria aparecer");
            Assert.AreEqual(new StatChange { Stat = WeaponStat.Reach, Delta = -1 }, changes[0], "o sai alcança menos");
            Assert.AreEqual(new StatChange { Stat = WeaponStat.Speed, Delta = 2 }, changes[1], "o sai é mais rápido");
            Assert.AreEqual(new StatChange { Stat = WeaponStat.Area, Delta = 1 }, changes[2], "o sai pega mais área");
            Assert.IsEmpty(WeaponRating.Difference(katana, katana), "armas iguais não têm diferença: a tela mostra \"igual\"");
        }

        static void AssertScores(WeaponScores s, int damage, int reach, int speed, int area, string weapon)
        {
            Assert.AreEqual(new[] { damage, reach, speed, area }, new[] { s.Damage, s.Reach, s.Speed, s.Area },
                weapon + " deveria ter Dano/Alcance/Velocidade/Área " + damage + "/" + reach + "/" + speed + "/" + area);
        }
    }
}
