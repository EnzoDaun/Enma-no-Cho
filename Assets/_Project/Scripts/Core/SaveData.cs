using System;
using System.Collections.Generic;

namespace Game.Core
{
    // O que o santuário guarda (design, seção 3, "Salvar"). Campos públicos porque o JsonUtility do Unity só grava
    // campo; arma, itens e poderes vão pelo nome do asset. A vida máxima não entra: vem dos amuletos pelo Attributes.
    [Serializable]
    public class SaveData
    {
        public const string DefaultWeapon = "Katana";
        public const string DefaultAttackPower = "Shuriken";
        // Ferreiro: até 2 níveis (design, seção 5).
        public const int MaxWeaponLevel = 2;
        public const int Worlds = 3;
        public const int EquipmentSlots = 2;

        public string name;
        public string weapon;
        public int weaponLevel;
        public int coins;
        public string[] equipment;
        public string[] amulets;
        public string[] powers;
        public string attackPower;
        public int world;

        // O leitor de JSON e a fonte chegam por parâmetro: o Core não enxerga o Unity (design, seção 8). Devolve null
        // quando não há save que se aproveite, para o menu tratar como "sem save".
        public static SaveData Load(string json, Func<string, SaveData> parse, Predicate<char> drawable, SaveCatalog known)
        {
            if (string.IsNullOrEmpty(json))
                return null;
            SaveData data;
            try
            {
                data = parse(json);
            }
            // O leitor do Unity lança tipos diferentes conforme o defeito do texto; qualquer um deles é save estragado,
            // e deixar a exceção subir travaria o menu.
            catch (Exception)
            {
                return null;
            }
            if (data == null)
                return null;

            data.name = PlayerName.Clean(data.name, drawable);
            if (data.weapon == null || !known.Weapons.Contains(data.weapon))
                data.weapon = DefaultWeapon;
            data.weaponLevel = Clamp(data.weaponLevel, 0, MaxWeaponLevel);
            data.coins = Math.Max(0, data.coins);
            data.world = Clamp(data.world, 1, Worlds);
            data.equipment = KnownOnce(data.equipment, known.Equipment, EquipmentSlots);
            data.amulets = KnownOnce(data.amulets, known.Amulets, int.MaxValue);
            data.powers = KnownOnce(data.powers, known.Powers, int.MaxValue);
            // O poder do botão direito tem de estar entre os poderes salvos: com o Raiton no botão e fora da lista, o
            // ninja usaria um poder que não aprendeu. O shuriken é de todos e não precisa estar na lista.
            bool usable = data.attackPower != null && known.AttackPowers.Contains(data.attackPower)
                && (data.attackPower == DefaultAttackPower || Array.IndexOf(data.powers, data.attackPower) >= 0);
            if (!usable)
                data.attackPower = DefaultAttackPower;
            return data;
        }

        static int Clamp(int value, int min, int max) => Math.Min(max, Math.Max(min, value));

        // Repetido somaria o mesmo item duas vezes; desconhecido não tem asset para pôr no ninja.
        static string[] KnownOnce(string[] names, HashSet<string> known, int max)
        {
            var kept = new List<string>();
            if (names == null)
                return kept.ToArray();
            foreach (var n in names)
                if (n != null && known.Contains(n) && !kept.Contains(n) && kept.Count < max)
                    kept.Add(n);
            return kept.ToArray();
        }
    }

    // Os nomes que o jogo conhece: o que não estiver aqui veio de save editado ou de uma versão antiga.
    public class SaveCatalog
    {
        public readonly HashSet<string> Weapons, Equipment, Amulets, Powers, AttackPowers;

        public SaveCatalog(IEnumerable<string> weapons, IEnumerable<string> equipment, IEnumerable<string> amulets,
            IEnumerable<string> powers, IEnumerable<string> attackPowers)
        {
            Weapons = new HashSet<string>(weapons);
            Equipment = new HashSet<string>(equipment);
            Amulets = new HashSet<string>(amulets);
            Powers = new HashSet<string>(powers);
            AttackPowers = new HashSet<string>(attackPowers);
        }
    }
}
