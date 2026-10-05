using System;

namespace Game.Core
{
    // A ordem segue as colunas das folhas do Ninja Adventure: baixo, cima, esquerda, direita.
    public enum Direction { Down, Up, Left, Right }

    // Para onde o ninja olha (design, seção 4). Seguir sempre a mira faria o ninja correr de costas,
    // porque o pacote não tem animação de andar de costas.
    public class Facing
    {
        public Direction Current { get; private set; } = Direction.Down;

        public Direction Update(float moveX, float moveY, float aimX, float aimY, bool attacking)
        {
            bool moving = moveX != 0f || moveY != 0f;

            if (!attacking && moving)
                Current = FromVector(moveX, moveY, Current);
            else
                Current = FromVector(aimX, aimY, Current);

            return Current;
        }

        // No empate vence o horizontal: sem uma regra fixa, a diagonal exata faria a direção tremer entre duas.
        public static Direction FromVector(float x, float y, Direction fallback)
        {
            if (x == 0f && y == 0f)
                return fallback;

            if (Math.Abs(x) >= Math.Abs(y))
                return x < 0f ? Direction.Left : Direction.Right;

            return y < 0f ? Direction.Down : Direction.Up;
        }
    }
}
