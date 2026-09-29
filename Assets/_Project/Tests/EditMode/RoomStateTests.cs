using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class RoomStateTests
    {
        [Test]
        public void StaysLocked_WhileAnyEnemyIsAlive()
        {
            var room = new RoomState(enemyCount: 2);

            room.RegisterEnemyDeath();

            Assert.IsFalse(room.IsCleared, "com um inimigo ainda vivo a sala deveria continuar trancada");
        }

        [Test]
        public void Opens_WhenLastEnemyDies()
        {
            var room = new RoomState(enemyCount: 2);

            room.RegisterEnemyDeath();
            room.RegisterEnemyDeath();

            Assert.IsTrue(room.IsCleared, "com o último inimigo morto a sala deveria abrir");
        }

        [Test]
        public void Cleared_FiresOnlyOnce()
        {
            var room = new RoomState(enemyCount: 1);
            var clears = 0;
            room.Cleared += () => clears++;

            room.RegisterEnemyDeath();
            room.RegisterEnemyDeath();

            Assert.AreEqual(1, clears, "o evento de sala concluída deveria disparar uma única vez");
        }

        [Test]
        public void RoomWithoutEnemies_StartsCleared()
        {
            var room = new RoomState(enemyCount: 0);

            Assert.IsTrue(room.IsCleared, "uma sala sem inimigos deveria começar concluída");
        }
    }
}
