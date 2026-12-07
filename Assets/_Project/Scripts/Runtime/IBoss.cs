using System;
using System.Collections.Generic;

namespace Game.Runtime
{
    // O que o HUD, a recompensa e o selo do torii leem de um chefe (design, seções 3 e 4), seja o Fujin, o Raijin ou o Oni.
    // Os três não têm classe base: cada um é uma máquina de estados própria (seção 8).
    public interface IBoss : IHealthView
    {
        event Action Died;
        // O nome na barra, do asset do chefe: "Oni do Sanzu".
        string DisplayName { get; }
        // Onde fica a marca da segunda fase na barra; 0 é sem segunda fase (o Fujin).
        float PhaseTwoThreshold { get; }
    }

    // O chefe ligado agora, para a barra: o chefe só fica ligado na arena dele. Sem o registro, o HUD teria de guardar um
    // campo por chefe, e o Fujin e o Raijin entram na cena só com o MU-07.
    public static class Bosses
    {
        static readonly List<IBoss> active = new List<IBoss>();

        // O último que ligou; null fora das arenas.
        public static IBoss Current => active.Count > 0 ? active[active.Count - 1] : null;

        public static void Add(IBoss boss)
        {
            if (!active.Contains(boss))
                active.Add(boss);
        }

        public static void Remove(IBoss boss) => active.Remove(boss);
    }
}
