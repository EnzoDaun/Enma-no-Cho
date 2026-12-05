using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class EnmaPoseTests
    {
        // "O falando toca enquanto o texto do Enma entra" (critério do NI-05).
        [Test]
        public void EnmaLineTyping_Talks()
        {
            Assert.IsTrue(EnmaPose.Talking(boxOpen: true, enmaSpeaks: true, textFinished: false), "a fala do Enma entrando: ele gesticula");
        }

        [Test]
        public void EnmaLineFinished_IsIdle()
        {
            Assert.IsFalse(EnmaPose.Talking(boxOpen: true, enmaSpeaks: true, textFinished: true), "a fala inteira na tela, esperando o clique: ele para");
        }

        [Test]
        public void ShinobiLineTyping_IsIdle()
        {
            Assert.IsFalse(EnmaPose.Talking(boxOpen: true, enmaSpeaks: false, textFinished: false), "a fala é do ninja: o Enma não gesticula");
        }

        [Test]
        public void BoxClosed_IsIdle()
        {
            Assert.IsFalse(EnmaPose.Talking(boxOpen: false, enmaSpeaks: true, textFinished: false), "sem caixa aberta, ninguém fala");
        }
    }
}
