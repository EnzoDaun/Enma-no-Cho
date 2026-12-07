using System.Collections.Generic;

namespace Game.Core
{
    // Quem está andando na cena e se o roteiro trocou a animação dele no caminho (IN-08): ao chegar, o parado só entra
    // se ninguém pediu outra pose, senão apagaria o ataque que o roteiro pediu no mesmo quadro da chegada.
    public class CutsceneWalks
    {
        readonly HashSet<string> walking = new HashSet<string>();

        public void Start(string actor) => walking.Add(actor);

        public void Posed(string actor) => walking.Remove(actor);

        // Devolve se o parado deve tocar na chegada.
        public bool Arrive(string actor) => walking.Remove(actor);
    }
}
