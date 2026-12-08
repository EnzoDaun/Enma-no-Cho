using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // A chegada de quem anda na cena: na emboscada, os ninjas dos lados chegam depois do ataque pedido, e sem a regra o
    // parado da chegada apagaria a pose de ataque deles.
    public class CutsceneWalksTests
    {
        [Test]
        public void WalkWithoutPose_PlaysIdleOnArrival()
        {
            var walks = new CutsceneWalks();
            walks.Start("enemy1");
            Assert.IsTrue(walks.Arrive("enemy1"));
        }

        [Test]
        public void PoseDuringTheWalk_KeepsItOnArrival()
        {
            var walks = new CutsceneWalks();
            walks.Start("enemy1");
            walks.Posed("enemy1");
            Assert.IsFalse(walks.Arrive("enemy1"));
        }

        [Test]
        public void PoseBeforeTheWalk_DoesNotCountForTheNewWalk()
        {
            var walks = new CutsceneWalks();
            walks.Posed("enemy1");
            walks.Start("enemy1");
            Assert.IsTrue(walks.Arrive("enemy1"));
        }

        [Test]
        public void OneActorsPose_DoesNotHoldAnothersIdle()
        {
            var walks = new CutsceneWalks();
            walks.Start("enemy1");
            walks.Start("enemy2");
            walks.Posed("enemy1");
            Assert.IsTrue(walks.Arrive("enemy2"));
        }
    }
}
