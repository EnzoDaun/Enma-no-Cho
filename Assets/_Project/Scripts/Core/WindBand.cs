using System;

namespace Game.Core
{
    // A faixa da rajada do Fujin (design, seção 6): do Fujin na direção do vento, até a parede. O aviso no chão e o
    // empurrão usam esta mesma conta: um aviso diferente da área que empurra obrigaria a decorar o golpe.
    public class WindBand
    {
        readonly float originX, originY, alongX, alongY, length, halfWidth;

        public WindBand(float originX, float originY, float directionX, float directionY, float length, float width)
        {
            this.originX = originX;
            this.originY = originY;
            // Quem chama passa o vetor até o ninja: sem normalizar, a distância no eixo sairia multiplicada por ele.
            float size = (float)Math.Sqrt(directionX * directionX + directionY * directionY);
            alongX = size > 0f ? directionX / size : 0f;
            alongY = size > 0f ? directionY / size : -1f;
            this.length = length;
            halfWidth = width / 2f;
        }

        public bool Contains(float x, float y)
        {
            float dx = x - originX, dy = y - originY;
            float along = dx * alongX + dy * alongY;
            // O lado é a perpendicular à esquerda do vento; o sinal não importa, só a distância.
            float side = -dx * alongY + dy * alongX;
            return along >= 0f && along <= length && Math.Abs(side) <= halfWidth;
        }

        // Começo à esquerda, fim à esquerda, fim à direita e começo à direita: a ordem do contorno do GroundMark.
        public (float x, float y)[] Corners()
        {
            float sideX = -alongY * halfWidth, sideY = alongX * halfWidth;
            float endX = originX + alongX * length, endY = originY + alongY * length;
            return new[]
            {
                (originX + sideX, originY + sideY),
                (endX + sideX, endY + sideY),
                (endX - sideX, endY - sideY),
                (originX - sideX, originY - sideY),
            };
        }
    }
}
