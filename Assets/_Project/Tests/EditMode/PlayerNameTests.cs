using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class PlayerNameTests
    {
        // A fonte do jogo, simplificada: letras, dígitos e espaço; "@" não tem desenho.
        static bool Drawable(char c) => char.IsLetterOrDigit(c) || c == ' ';

        [Test]
        public void ValidName_StaysTheSame()
        {
            Assert.AreEqual("Kenji", PlayerName.Clean("Kenji", Drawable), "um nome válido não deveria mudar");
        }

        [Test]
        public void SpacesAtTheEnds_AreRemoved()
        {
            Assert.AreEqual("Kenji", PlayerName.Clean("  Kenji  ", Drawable), "os espaços nas pontas deveriam sair");
        }

        [Test]
        public void EmptyName_BecomesShinobi()
        {
            Assert.AreEqual("Shinobi", PlayerName.Clean("", Drawable), "nome vazio deveria virar Shinobi");
            Assert.AreEqual("Shinobi", PlayerName.Clean("   ", Drawable), "nome só com espaços deveria virar Shinobi");
        }

        [Test]
        public void LongName_IsCutAtTwelveLetters()
        {
            Assert.AreEqual("Abcdefghijkl", PlayerName.Clean("Abcdefghijklmnop", Drawable), "nome longo deveria ser cortado nas 12 primeiras letras");
        }

        [Test]
        public void CharactersTheFontCannotDraw_AreRejected()
        {
            Assert.AreEqual("Kenji", PlayerName.Clean("Ke@nji", Drawable), "letra sem desenho na fonte deveria ser recusada");
        }
    }
}
