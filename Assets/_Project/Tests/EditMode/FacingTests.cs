using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class FacingTests
    {
        [Test]
        public void StartsFacingDown()
        {
            var facing = new Facing();

            Assert.AreEqual(Direction.Down, facing.Current, "antes de qualquer entrada o ninja deveria olhar para a câmera");
        }

        [Test]
        public void Walking_FacesMoveDirection()
        {
            var facing = new Facing();

            var result = facing.Update(moveX: 0f, moveY: 1f, aimX: 1f, aimY: 0f, attacking: false);

            Assert.AreEqual(Direction.Up, result, "andando para cima com a mira à direita, deveria olhar para cima");
        }

        [Test]
        public void Diagonal_LargerAxisWins()
        {
            var facing = new Facing();

            var result = facing.Update(moveX: 0.6f, moveY: 0.8f, aimX: 0f, aimY: 0f, attacking: false);

            Assert.AreEqual(Direction.Up, result, "na diagonal (0,6; 0,8) o eixo vertical é maior e deveria vencer");
        }

        [Test]
        public void Diagonal_Tie_HorizontalWins()
        {
            var facing = new Facing();

            var result = facing.Update(moveX: -1f, moveY: 1f, aimX: 0f, aimY: 0f, attacking: false);

            Assert.AreEqual(Direction.Left, result, "na diagonal empatada o horizontal deveria vencer");
        }

        [Test]
        public void Attacking_FacesAim_EvenWhileWalking()
        {
            var facing = new Facing();

            var result = facing.Update(moveX: 0f, moveY: 1f, aimX: -1f, aimY: 0f, attacking: true);

            Assert.AreEqual(Direction.Left, result, "atacando, deveria olhar para a mira mesmo andando para cima");
        }

        [Test]
        public void Idle_FacesAim()
        {
            var facing = new Facing();

            var result = facing.Update(moveX: 0f, moveY: 0f, aimX: 1f, aimY: 0f, attacking: false);

            Assert.AreEqual(Direction.Right, result, "parado, deveria olhar para a mira");
        }

        [Test]
        public void NoMoveAndNoAim_KeepsLastDirection()
        {
            var facing = new Facing();
            facing.Update(moveX: -1f, moveY: 0f, aimX: 0f, aimY: 0f, attacking: false);

            var result = facing.Update(moveX: 0f, moveY: 0f, aimX: 0f, aimY: 0f, attacking: false);

            Assert.AreEqual(Direction.Left, result, "sem movimento e sem mira, deveria manter a última direção");
        }
    }
}
