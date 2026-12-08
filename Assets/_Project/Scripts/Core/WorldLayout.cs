using System;
using System.Collections.Generic;

namespace Game.Core
{
    // Um ponto em tiles do mundo, com y para cima.
    public struct TilePoint
    {
        public int X;
        public int Y;

        public TilePoint(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    // Onde cada sala do mundo fica (design, seções 3 e 8): a saída de uma encosta na entrada da próxima,
    // com as portas alinhadas. A posição de uma sala é o tile da coluna 0, linha 0 dela (o canto de cima).
    public static class WorldLayout
    {
        public static TilePoint[] Place(IList<RoomLayout> rooms)
        {
            var places = new TilePoint[rooms.Count];
            for (int i = 1; i < rooms.Count; i++)
            {
                var exit = rooms[i - 1].Exit;
                var entrance = rooms[i].Entrance;
                if (!exit.HasValue || !entrance.HasValue)
                    throw new FormatException($"a sala {i - 1} precisa de saída e a sala {i} de entrada para se encostarem");
                if (entrance.Value.Side != Opposite(exit.Value.Side))
                    throw new FormatException($"a saída da sala {i - 1} ({exit.Value.Side}) não encara a entrada da sala {i} ({entrance.Value.Side})");
                // Com comprimentos diferentes, um tile de uma abertura daria para a parede, ou para fora, da outra sala.
                if (exit.Value.Length != entrance.Value.Length)
                    throw new FormatException($"a saída da sala {i - 1} tem comprimento {exit.Value.Length} e a entrada da sala {i}, {entrance.Value.Length}");

                // A entrada fica no tile vizinho da saída, do lado de fora dela.
                var exitTile = DoorTile(places[i - 1], exit.Value);
                var step = Outward(exit.Value.Side);
                var entranceTile = new TilePoint(exitTile.X + step.X, exitTile.Y + step.Y);
                // A origem da sala sai da porta de volta: a linha da sala conta para baixo e o y do mundo para cima,
                // por isso a coluna se subtrai e a linha se soma. Com os dois subtraídos, a sala subiria em vez de descer.
                places[i] = new TilePoint(entranceTile.X - entrance.Value.Column, entranceTile.Y + entrance.Value.Row);

                for (int j = 0; j < i; j++)
                    if (Overlap(places[i], places[j]))
                        throw new FormatException($"a sala {i} cairia em cima da sala {j}");
            }
            return places;
        }

        // O tile do mundo onde a porta da sala fica.
        public static TilePoint DoorTile(TilePoint origin, Door door) => new TilePoint(origin.X + door.Column, origin.Y - door.Row);

        static DoorSide Opposite(DoorSide side) =>
            side == DoorSide.Left ? DoorSide.Right
            : side == DoorSide.Right ? DoorSide.Left
            : side == DoorSide.Top ? DoorSide.Bottom
            : DoorSide.Top;

        static TilePoint Outward(DoorSide side) =>
            side == DoorSide.Left ? new TilePoint(-1, 0)
            : side == DoorSide.Right ? new TilePoint(1, 0)
            : side == DoorSide.Top ? new TilePoint(0, 1)
            : new TilePoint(0, -1);

        static bool Overlap(TilePoint a, TilePoint b) =>
            Math.Abs(a.X - b.X) < RoomLayout.Width && Math.Abs(a.Y - b.Y) < RoomLayout.Height;
    }
}
