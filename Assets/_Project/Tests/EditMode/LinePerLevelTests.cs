using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class LinePerLevelTests
    {
        static readonly string[] Offers = { "oferta do +0", "oferta do +1" };

        [Test]
        public void LevelZero_GivesTheFirstLine()
        {
            Assert.AreEqual("oferta do +0", LinePerLevel.Pick(Offers, 0),
                "com a arma no +0, o ferreiro usa a primeira fala");
        }

        [Test]
        public void LevelOne_GivesTheSecondLine()
        {
            Assert.AreEqual("oferta do +1", LinePerLevel.Pick(Offers, 1),
                "com a arma no +1, o ferreiro usa a segunda fala");
        }

        [Test]
        public void LevelBeyondTheList_GivesTheLastLine()
        {
            Assert.AreEqual("oferta do +1", LinePerLevel.Pick(Offers, 5),
                "se o máximo da forja subir sem fala nova, o ferreiro repete a última em vez de quebrar");
        }

        [Test]
        public void EmptyList_GivesEmptyText()
        {
            Assert.AreEqual("", LinePerLevel.Pick(new string[0], 0),
                "sem falas, a caixa recebe texto vazio em vez de quebrar");
        }
    }
}
