using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // A corda da porta trancada cobre a abertura que se vê, que é mais larga que os tiles da porta: sem o meio tile
    // de cada lado, sobra um vão na beirada; sem o espelho na direita, o papel fica do lado de fora da sala.
    public class LockedDoorShapeTests
    {
        [Test]
        public void TopDoorOfTwoTiles_IsThreeTilesWideAndHorizontal()
        {
            var shape = LockedDoorShape.For(new Door(9, 0, DoorSide.Top, 2));
            Assert.AreEqual((3f, 1f), (shape.Width, shape.Height));
            Assert.IsFalse(shape.Vertical);
        }

        [Test]
        public void BottomDoorOfOneTile_IsTheWholeDrawing()
        {
            var shape = LockedDoorShape.For(new Door(9, 10, DoorSide.Bottom));
            Assert.AreEqual((2f, 1f), (shape.Width, shape.Height));
        }

        [Test]
        public void LeftDoorOfThreeTiles_IsFourTilesTallVerticalAndNotMirrored()
        {
            var shape = LockedDoorShape.For(new Door(0, 4, DoorSide.Left, 3));
            Assert.AreEqual((1f, 4f), (shape.Width, shape.Height));
            Assert.IsTrue(shape.Vertical);
            Assert.IsFalse(shape.Mirrored, "a arte das portas dos lados já vem desenhada para a borda esquerda");
        }

        [Test]
        public void RightDoor_IsMirrored()
        {
            var shape = LockedDoorShape.For(new Door(19, 4, DoorSide.Right, 2));
            Assert.IsTrue(shape.Vertical);
            Assert.IsTrue(shape.Mirrored);
        }

        [Test]
        public void HorizontalDoor_IsCenteredOnItsRowToTheRight()
        {
            var shape = LockedDoorShape.For(new Door(9, 0, DoorSide.Top, 3));
            Assert.AreEqual((1f, 0f), (shape.CenterX, shape.CenterY));
        }

        [Test]
        public void SideDoor_IsCenteredOnItsRowDownward()
        {
            // As linhas do texto crescem para baixo, e o y do mundo, para cima.
            var shape = LockedDoorShape.For(new Door(0, 4, DoorSide.Left, 2));
            Assert.AreEqual((0f, -0.5f), (shape.CenterX, shape.CenterY));
        }
    }
}
