using System;

namespace Game.Core
{
    public class RoomState
    {
        public event Action Cleared;

        public int EnemiesAlive { get; private set; }
        public bool IsCleared => EnemiesAlive == 0;

        // Uma sala sem inimigos nasce concluída sem disparar `Cleared`: ninguém assinou o evento ainda
        // dentro do construtor, então quem monta a sala precisa consultar `IsCleared` ao entrar.
        public RoomState(int enemyCount)
        {
            EnemiesAlive = enemyCount;
        }

        public void RegisterEnemyDeath()
        {
            if (IsCleared)
                return;

            EnemiesAlive--;

            if (IsCleared)
                Cleared?.Invoke();
        }
    }
}
