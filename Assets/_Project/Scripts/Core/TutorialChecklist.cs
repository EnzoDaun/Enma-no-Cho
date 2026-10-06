namespace Game.Core
{
    // As ações que o painel da primeira sala ensina (design, seção 3); cada linha some quando é feita.
    public class TutorialChecklist
    {
        readonly bool[] done;
        int doneCount;
        bool forced;

        public bool IsFinished => forced || doneCount == done.Length;

        public TutorialChecklist(int actionCount)
        {
            done = new bool[actionCount];
        }

        public bool IsDone(int action) => done[action];

        // Repetir a ação não conta de novo: sem a trava, andar três vezes terminaria a lista.
        public void Mark(int action)
        {
            if (done[action])
                return;
            done[action] = true;
            doneCount++;
        }

        // A sala limpa encerra o painel mesmo com ações pendentes: ensinar ali não faz mais sentido.
        public void Finish() => forced = true;
    }
}
