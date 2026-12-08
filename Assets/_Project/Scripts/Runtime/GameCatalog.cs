using System;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // As armas e os itens que o save cita pelo nome (SF-02): o menu e a cena acham o asset por aqui.
    [CreateAssetMenu(menuName = "Enma/Catálogo do save")]
    public class GameCatalog : ScriptableObject
    {
        [SerializeField] WeaponStats[] weapons = new WeaponStats[0];
        [SerializeField] ItemStats[] items = new ItemStats[0];

        public SaveCatalog Known => new SaveCatalog(
            weapons.Select(w => w.name),
            items.Where(i => !i.amulet).Select(i => i.name),
            items.Where(i => i.amulet).Select(i => i.name),
            new[] { PowerLesson.Futon.ToString(), PowerLesson.Raiton.ToString() },
            Enum.GetNames(typeof(AttackPower)));

        public WeaponStats Weapon(string name) => Array.Find(weapons, w => w.name == name);
        public ItemStats Item(string name) => Array.Find(items, i => i.name == name);
    }
}
