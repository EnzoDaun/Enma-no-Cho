namespace Game.Core
{
    public enum CharacterAction { Idle, Walk, Attack, Jump, Death }

    // Nomes dos estados dos Animators dos personagens: "ação_direção", como os clipes da arte própria.
    // A tabela pronta evita montar uma string nova a cada quadro.
    public static class CharacterAnimation
    {
        // A morte sem direção dos controladores da demo; sai quando o último deles (o do monge) for trocado.
        public const string Death = "death";

        static readonly string[,] names = Build();

        public static string State(CharacterAction action, Direction direction) => names[(int)action, (int)direction];

        // A ordem segue o enum CharacterAction.
        static string[,] Build()
        {
            var actions = new[] { "idle", "walk", "attack", "jump", "death" };
            var directions = new[] { "down", "up", "left", "right" };
            var table = new string[actions.Length, directions.Length];
            for (int a = 0; a < actions.Length; a++)
                for (int d = 0; d < directions.Length; d++)
                    table[a, d] = actions[a] + "_" + directions[d];
            return table;
        }
    }
}
