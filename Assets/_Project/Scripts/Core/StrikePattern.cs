using System;

namespace Game.Core
{
    // Onde caem os círculos dos raios do Raijin (design, seção 6). A conta fica fora do Unity para ser testada; quem
    // mostra os círculos converte para Vector2.
    public static class StrikePattern
    {
        // O primeiro em cima do ninja, que obriga a sair do lugar; os outros em volta, à mesma distância e espalhados por
        // igual a partir do ângulo pedido, para não sobrar um lado inteiro livre. A segunda fase só pede um a mais.
        public static (float x, float y)[] Marked(float targetX, float targetY, int count, float distance, float startAngleDegrees)
        {
            var points = new (float x, float y)[count];
            if (count == 0)
                return points;
            points[0] = (targetX, targetY);
            int around = count - 1;
            for (int i = 0; i < around; i++)
            {
                double angle = (startAngleDegrees + 360.0 * i / around) * Math.PI / 180.0;
                points[i + 1] = (targetX + (float)(Math.Cos(angle) * distance), targetY + (float)(Math.Sin(angle) * distance));
            }
            return points;
        }

        // A fila do Raijin até onde o ninja estava, com o mesmo passo: o primeiro círculo já um passo à frente dele, para o
        // raio não cair em cima de quem o lança, e o último no ponto do ninja.
        public static (float x, float y)[] Line(float fromX, float fromY, float toX, float toY, int count)
        {
            var points = new (float x, float y)[count];
            for (int i = 0; i < count; i++)
            {
                float t = (i + 1f) / count;
                points[i] = (fromX + (toX - fromX) * t, fromY + (toY - fromY) * t);
            }
            return points;
        }
    }
}
