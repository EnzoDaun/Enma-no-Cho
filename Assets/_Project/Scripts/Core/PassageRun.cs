using System.Collections.Generic;

namespace Game.Core
{
    // A passagem do torii na borda de cima da arena (CH-05): as caixas invisíveis vizinhas, de 1 tile cada, que contêm a
    // coluna do selo. Sem a regra, o selo abriria o recuo do altar, que também é chão encostado na borda.
    public static class PassageRun
    {
        // Os índices, em centers, das caixas da passagem; vazio quando o selo não está sobre nenhuma caixa.
        public static List<int> Find(IReadOnlyList<float> centers, float sealX)
        {
            var run = new List<int>();
            int start = Nearest(centers, sealX, 0.5f);
            if (start < 0)
                return run;
            run.Add(start);
            // Anda tile a tile para cada lado enquanto houver caixa vizinha: a ordem das caixas não importa.
            foreach (float step in new[] { -1f, 1f })
            {
                float x = centers[start] + step;
                int next;
                while ((next = Nearest(centers, x, 0.1f)) >= 0)
                {
                    run.Add(next);
                    x += step;
                }
            }
            return run;
        }

        // A caixa cujo centro está a até tolerance de x; -1 se nenhuma. A tolerância absorve o erro do float.
        static int Nearest(IReadOnlyList<float> centers, float x, float tolerance)
        {
            for (int i = 0; i < centers.Count; i++)
                if (System.Math.Abs(centers[i] - x) <= tolerance)
                    return i;
            return -1;
        }
    }
}
