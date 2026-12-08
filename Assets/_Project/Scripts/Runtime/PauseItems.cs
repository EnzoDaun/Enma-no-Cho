using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Os equipáveis e os amuletos na pausa, com uma linha que diz o que cada um faz (design, seção 4). Na pausa não cabe
    // uma linha por item: o ícone sob o mouse escreve a dele, e sem nada sob o mouse a linha descreve o poder do botão
    // direito, que não tem ícone no jogo. Os números vêm dos assets, os donos deles.
    public class PauseItems : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] PlayerStats stats;
        // Dois equipáveis e dois amuletos no máximo: o de vida vem do Fujin e o de Ki, do Raijin.
        [SerializeField] PauseTip[] slots;
        [SerializeField] Text line;

        string powerText;
        readonly List<ItemStats> shown = new List<ItemStats>();

        // O painel liga junto com a pausa: o que o ninja tem é lido de novo a cada vez que ela abre.
        void OnEnable() => Refresh();

        public void Refresh()
        {
            shown.Clear();
            for (int slot = 0; slot < player.Equipment.Capacity; slot++)
                if (player.Equipment[slot] != null)
                    shown.Add(player.Equipment[slot]);
            shown.AddRange(player.Amulets);
            for (int i = 0; i < slots.Length; i++)
            {
                bool used = i < shown.Count;
                slots[i].gameObject.SetActive(used);
                if (used)
                    slots[i].Show(this, shown[i].icon, shown[i].Description);
            }
            powerText = RunProgress.Powers.Attack == AttackPower.Raiton
                ? string.Format(stats.raitonDescription, stats.raitonCost, stats.raitonDamage)
                : string.Format(stats.shurikenDescription, stats.shurikenCost, stats.shurikenDamage);
            line.text = powerText;
        }

        public void Hover(string text) => line.text = text;

        public void Unhover() => line.text = powerText;
    }
}
