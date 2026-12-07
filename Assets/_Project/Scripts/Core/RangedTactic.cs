namespace Game.Core
{
    public enum RangedMove { Approach, Retreat, Shoot }

    // O que o atirador faz a cada momento (design, seção 6): mantém a distância média e atira; se o ninja chega
    // perto, recua antes de atirar de novo.
    public static class RangedTactic
    {
        // Recuar vem primeiro: perto demais, nem a vista importa. Sem vista, o tiro bateria na parede. Com o recuo
        // travado pela parede (IN-07), a regra de perto não vale: encostado, recuar não o tira do alcance da katana, e
        // ele só levaria golpe.
        public static RangedMove Decide(float distance, bool inSight, float retreatBelow, float shootWithin, bool retreatBlocked)
        {
            if (distance < retreatBelow && !retreatBlocked)
                return RangedMove.Retreat;
            return inSight && distance <= shootWithin ? RangedMove.Shoot : RangedMove.Approach;
        }
    }
}
