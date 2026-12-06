using System.Collections.Generic;

namespace Game.Core
{
    // Os espaços de equipável do ninja (design, seção 4): qualquer item cabe em qualquer espaço, e com todos cheios
    // o novo entra no lugar do mais antigo, que fica no chão. No lugar dele, e não no fim da fila: assim os
    // quadrinhos do HUD não trocam de posição a cada troca.
    public class EquipmentSlots<T> where T : class
    {
        public int Capacity { get; }

        readonly T[] items;
        // Os espaços na ordem em que foram preenchidos: o primeiro é o do item mais antigo.
        readonly Queue<int> byAge = new Queue<int>();

        public EquipmentSlots(int capacity)
        {
            Capacity = capacity;
            items = new T[capacity];
        }

        // O que está no espaço; null é espaço vazio.
        public T this[int slot] => items[slot];

        // Devolve o que saiu, para ficar no chão; null quando havia espaço livre.
        public T Put(T item)
        {
            int free = System.Array.IndexOf(items, null);
            int slot = free >= 0 ? free : byAge.Dequeue();
            T left = items[slot];
            items[slot] = item;
            byAge.Enqueue(slot);
            return left;
        }
    }
}
