using System;
using System.Collections.Generic;

namespace Game.Core
{
    // O que um item soma aos atributos; negativo tira, como a Velocidade da Máscara de Oni.
    public readonly struct AttributeBonus
    {
        public readonly int Health, Ki, Strength, Speed;

        public AttributeBonus(int health = 0, int ki = 0, int strength = 0, int speed = 0)
        {
            Health = health;
            Ki = ki;
            Strength = strength;
            Speed = speed;
        }
    }

    // Os atributos do ninja (design, seção 4): os valores de partida mais o que os equipáveis e os
    // amuletos somam.
    public class Attributes
    {
        public int Health => Total(b => b.Health);
        public int Ki => Total(b => b.Ki);
        public int Strength => Total(b => b.Strength);
        public int Speed => Total(b => b.Speed);

        readonly AttributeBonus start;
        readonly List<AttributeBonus> equipped = new List<AttributeBonus>();
        readonly List<AttributeBonus> amulets = new List<AttributeBonus>();

        public Attributes(int health, int ki, int strength, int speed)
        {
            start = new AttributeBonus(health, ki, strength, speed);
        }

        public void Equip(AttributeBonus item) => equipped.Add(item);

        // Tirar o que não está equipado é erro de quem chama, como tirar um amuleto: falha alto.
        public void Unequip(AttributeBonus item)
        {
            if (!equipped.Remove(item))
                throw new InvalidOperationException("Tirar um item que não está equipado.");
        }

        public void AddAmulet(AttributeBonus amulet) => amulets.Add(amulet);

        int Total(Func<AttributeBonus, int> of)
        {
            int total = of(start);
            foreach (var amulet in amulets)
                total += of(amulet);
            foreach (var item in equipped)
                total += of(item);
            return total;
        }
    }
}
