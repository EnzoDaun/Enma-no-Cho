namespace Game.Core
{
    public enum RangedMove { Approach, Retreat, Shoot }

    // O que o atirador faz a cada momento (design, seção 6): mantém a distância média e atira; se o ninja chega
    // perto, recua antes de atirar de novo.
    public static class RangedTactic
    {
        // Recuar vem primeiro: perto demais, nem a vista importa. Sem vista, o tiro bateria na parede.
        public static RangedMove Decide(float distance, bool inSight, float retreatBelow, float shootWithin)
        {
            if (distance < retreatBelow)
                return RangedMove.Retreat;
            return inSight && distance <= shootWithin ? RangedMove.Shoot : RangedMove.Approach;
        }
    }
}
