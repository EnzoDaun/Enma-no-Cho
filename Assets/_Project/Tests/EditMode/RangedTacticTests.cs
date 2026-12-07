using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class RangedTacticTests
    {
        // Recua com o ninja a menos de 2 unidades e atira até 5: a distância média do design, seção 6.
        const float RetreatBelow = 2f, ShootWithin = 5f;

        static RangedMove Decide(float distance, bool inSight, bool retreatBlocked = false) =>
            RangedTactic.Decide(distance, inSight, RetreatBelow, ShootWithin, retreatBlocked);

        [Test]
        public void FarOrOutOfSight_Approaches()
        {
            Assert.AreEqual(RangedMove.Approach, Decide(7f, true), "longe, ele se aproxima");
            Assert.AreEqual(RangedMove.Approach, Decide(3f, false), "sem vista, o tiro bateria na parede: ele se aproxima pelo caminho");
        }

        [Test]
        public void AtMiddleDistanceInSight_Shoots()
        {
            Assert.AreEqual(RangedMove.Shoot, Decide(3f, true), "no meio da faixa");
            Assert.AreEqual(RangedMove.Shoot, Decide(2f, true), "na borda de dentro da faixa");
            Assert.AreEqual(RangedMove.Shoot, Decide(5f, true), "na borda de fora da faixa");
        }

        // "Se o ninja chega perto, recua antes de atirar de novo" (design, seção 6): com espaço atrás, o recuo vale.
        [Test]
        public void TooClose_Retreats_EvenInSight()
        {
            Assert.AreEqual(RangedMove.Retreat, Decide(1.5f, true), "perto demais, mesmo vendo o ninja, ele recua");
        }

        // IN-07: encostado na parede, recuar não o tira do alcance da katana; parado ali, só levaria golpe.
        [Test]
        public void TooClose_RetreatBlocked_ShootsInSight()
        {
            Assert.AreEqual(RangedMove.Shoot, Decide(1.5f, true, retreatBlocked: true), "sem ter para onde recuar, vendo o ninja, ele atira");
        }

        [Test]
        public void TooClose_RetreatBlocked_OutOfSight_Approaches()
        {
            Assert.AreEqual(RangedMove.Approach, Decide(1.5f, false, retreatBlocked: true), "travado e com um pilar no meio, o tiro bateria nele: ele busca a vista pelo caminho");
        }
    }
}
