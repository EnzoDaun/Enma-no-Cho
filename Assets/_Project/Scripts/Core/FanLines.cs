using System;

namespace Game.Core
{
    // As direções de um leque de tiros (design, seção 6): o leque de fogo do Oni, de 5 linhas, e as lâminas de
    // vento do Fujin, de 3. A conta fica fora do Unity para ser testada; quem atira converte para Vector2.
    public static class FanLines
    {
        public static (float x, float y)[] Directions(float aimX, float aimY, int count, float spacingDegrees)
        {
            // Com o ninja em cima de quem atira não há mira: o leque abre para baixo, como o Facing começa.
            double aim = aimX == 0f && aimY == 0f ? -Math.PI / 2 : Math.Atan2(aimY, aimX);
            double spacing = spacingDegrees * Math.PI / 180.0;
            var lines = new (float x, float y)[count];
            // Do lado horário para o anti-horário, com a linha do meio na mira.
            for (int i = 0; i < count; i++)
            {
                double angle = aim + (i - (count - 1) / 2.0) * spacing;
                lines[i] = ((float)Math.Cos(angle), (float)Math.Sin(angle));
            }
            return lines;
        }
    }
}
