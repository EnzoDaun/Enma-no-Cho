using System.Collections.Generic;

namespace Game.Core
{
    // Um retângulo do Canvas, com o y para cima, como o Rect do Unity: o Game.Core não referencia o Unity.
    public readonly struct HudBox
    {
        public readonly float X, Y, Width, Height;

        public HudBox(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public float XMax => X + Width;
        public float YMax => Y + Height;

        // Encostar na borda não conta: a margem é quem separa.
        public bool Overlaps(HudBox other) => X < other.XMax && other.X < XMax && Y < other.YMax && other.Y < YMax;

        public HudBox At(float x, float y) => new HudBox(x, y, Width, Height);
    }

    // Onde vai o que o HUD mostra sobre um objeto do mundo, o ícone do E e a comparação da arma (NI-08): em cima dele;
    // se ali encostar no HUD, ao lado dele, descendo até sair de baixo das partes do HUD. Empurrar para a direita,
    // como antes, levava a comparação a 10 tiles da arma com o objeto no canto de cima à esquerda.
    public static class HudPlacement
    {
        public static HudBox Place(HudBox above, HudBox beside, IReadOnlyList<HudBox> hud, float margin)
        {
            if (FirstTouched(above, hud) < 0)
                return above;
            // Desce até não tocar em nenhuma: sair de baixo de uma parte pode cair em outra, mais abaixo, que
            // já tinha sido conferida. Termina porque cada passo só desce, e as partes são poucas.
            var box = beside;
            int touched;
            while ((touched = FirstTouched(box, hud)) >= 0)
                box = box.At(box.X, hud[touched].Y - margin - box.Height);
            return box;
        }

        static int FirstTouched(HudBox box, IReadOnlyList<HudBox> hud)
        {
            for (int i = 0; i < hud.Count; i++)
                if (box.Overlaps(hud[i]))
                    return i;
            return -1;
        }
    }
}
