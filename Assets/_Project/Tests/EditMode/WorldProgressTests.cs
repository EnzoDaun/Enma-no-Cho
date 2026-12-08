using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WorldProgressTests
    {
        [Test]
        public void NoGuardianDefeated_IsTheFirstWorld()
        {
            Assert.AreEqual(0, WorldProgress.Current(false, false), "sem chefe vencido, o Mundo 1");
        }

        [Test]
        public void FujinDefeated_IsTheSecondWorld()
        {
            Assert.AreEqual(1, WorldProgress.Current(true, false), "o Fujin caiu: morrer volta ao começo do Mundo 2");
        }

        [Test]
        public void FujinAndRaijinDefeated_IsTheThirdWorld()
        {
            Assert.AreEqual(2, WorldProgress.Current(true, true), "o Raijin também caiu: o Mundo 3");
        }
    }
}
