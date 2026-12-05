namespace Game.Core
{
    // O desenho da porta trancada (MU-08), em tiles: a corda tem pontas de 8 px e um meio de 16 px por tile da porta,
    // então passa meio tile para cada lado da fileira, por cima da beirada que alarga a abertura que se vê.
    public readonly struct LockedDoorShape
    {
        public readonly float Width;
        public readonly float Height;
        // O centro do desenho, a partir do centro do primeiro tile da porta, com y para cima.
        public readonly float CenterX;
        public readonly float CenterY;
        // Vertical usa a arte das portas dos lados; Mirrored a espelha na borda direita, com o papel para dentro.
        public readonly bool Vertical;
        public readonly bool Mirrored;

        public LockedDoorShape(float width, float height, float centerX, float centerY, bool vertical, bool mirrored)
        {
            Width = width;
            Height = height;
            CenterX = centerX;
            CenterY = centerY;
            Vertical = vertical;
            Mirrored = mirrored;
        }

        public static LockedDoorShape For(Door door)
        {
            bool vertical = door.Side == DoorSide.Left || door.Side == DoorSide.Right;
            float along = door.Length + 1f;
            float middle = (door.Length - 1) / 2f;
            return vertical
                ? new LockedDoorShape(1f, along, 0f, -middle, true, door.Side == DoorSide.Right)
                : new LockedDoorShape(along, 1f, middle, 0f, false, false);
        }
    }
}
