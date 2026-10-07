using System;
using System.Collections.Generic;

namespace Game.Core
{
    // Uma célula da grade da sala: coluna e linha do texto, com a linha 0 em cima.
    public struct GridCell : IEquatable<GridCell>
    {
        public int Column;
        public int Row;

        public GridCell(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public bool Equals(GridCell other) => Column == other.Column && Row == other.Row;
        public override bool Equals(object obj) => obj is GridCell other && Equals(other);
        public override int GetHashCode() => Column * 397 ^ Row;
        public override string ToString() => $"({Column}, {Row})";
    }

    // O caminho dos inimigos pela grade da sala (design, seções 6 e 8): A* em 8 direções, que só corta na
    // diagonal com os dois lados livres, para o inimigo não raspar na quina e travar de novo.
    public static class GridPath
    {
        const float Straight = 1f;
        const float Diagonal = 1.41421356f;

        // Do começo ao destino, os dois incluídos; vazio quando não há caminho. Começo ou destino numa célula
        // bloqueada (os pés encostados num pilar) usam a célula livre mais perto dela.
        public static List<GridCell> Find(Func<int, int, bool> blocked, int width, int height, GridCell start, GridCell goal)
        {
            Func<int, int, bool> free = (c, r) => c >= 0 && r >= 0 && c < width && r < height && !blocked(c, r);
            var path = new List<GridCell>();
            if (!NearestFree(free, width, height, start, out start) || !NearestFree(free, width, height, goal, out goal))
                return path;

            var cameFrom = new Dictionary<GridCell, GridCell>();
            var cost = new Dictionary<GridCell, float> { [start] = 0f };
            var closed = new HashSet<GridCell>();
            var open = new List<GridCell> { start };
            while (open.Count > 0)
            {
                // A sala tem 20x11 células: a lista aberta pequena dispensa uma fila de prioridade.
                int best = 0;
                for (int i = 1; i < open.Count; i++)
                    if (cost[open[i]] + Estimate(open[i], goal) < cost[open[best]] + Estimate(open[best], goal))
                        best = i;
                var current = open[best];
                open.RemoveAt(best);
                if (current.Equals(goal))
                {
                    for (var step = goal; ; step = cameFrom[step])
                    {
                        path.Add(step);
                        if (step.Equals(start))
                            break;
                    }
                    path.Reverse();
                    return path;
                }
                closed.Add(current);

                for (int dc = -1; dc <= 1; dc++)
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        if (dc == 0 && dr == 0)
                            continue;
                        var next = new GridCell(current.Column + dc, current.Row + dr);
                        if (!free(next.Column, next.Row) || closed.Contains(next))
                            continue;
                        bool diagonal = dc != 0 && dr != 0;
                        if (diagonal && (!free(current.Column + dc, current.Row) || !free(current.Column, current.Row + dr)))
                            continue;
                        float tentative = cost[current] + (diagonal ? Diagonal : Straight);
                        if (cost.TryGetValue(next, out var known) && tentative >= known)
                            continue;
                        cost[next] = tentative;
                        cameFrom[next] = current;
                        if (!open.Contains(next))
                            open.Add(next);
                    }
            }
            return path;
        }

        // Distância em 8 direções sem obstáculo: nunca passa do custo real, e o A* acha o caminho mais curto.
        static float Estimate(GridCell a, GridCell b)
        {
            int dx = Math.Abs(a.Column - b.Column), dy = Math.Abs(a.Row - b.Row);
            return Straight * Math.Max(dx, dy) + (Diagonal - Straight) * Math.Min(dx, dy);
        }

        // Em anéis crescentes em volta da célula; no empate, a mais perto em linha reta.
        static bool NearestFree(Func<int, int, bool> free, int width, int height, GridCell cell, out GridCell found)
        {
            found = cell;
            if (free(cell.Column, cell.Row))
                return true;
            int maxRing = Math.Max(width, height);
            for (int ring = 1; ring <= maxRing; ring++)
            {
                float bestDistance = float.MaxValue;
                for (int dc = -ring; dc <= ring; dc++)
                    for (int dr = -ring; dr <= ring; dr++)
                    {
                        if (Math.Max(Math.Abs(dc), Math.Abs(dr)) != ring || !free(cell.Column + dc, cell.Row + dr))
                            continue;
                        float distance = dc * dc + dr * dr;
                        if (distance < bestDistance)
                        {
                            bestDistance = distance;
                            found = new GridCell(cell.Column + dc, cell.Row + dr);
                        }
                    }
                if (bestDistance < float.MaxValue)
                    return true;
            }
            return false;
        }
    }
}
