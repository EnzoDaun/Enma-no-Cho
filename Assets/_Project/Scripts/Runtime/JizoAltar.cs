using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O altar de Jizō no santuário (design, seção 3): o E salva a partida e devolve os onigiris (seção 4).
    public class JizoAltar : Interactable
    {
        [SerializeField] string speakerName = "Jizō";
        [SerializeField] Sprite portrait;
        [TextArea] [SerializeField] string savedLine = "Jizō guarda o caminho que você já andou.";
        DialogBox dialog;
        PlayerController listener;

        public override bool CanInteract => dialog == null || !dialog.IsOpen;

        void Awake()
        {
            // A caixa fica desligada entre as conversas, e por isso a busca inclui os objetos inativos.
            dialog = FindAnyObjectByType<DialogBox>(FindObjectsInactive.Include);
            if (dialog == null)
                Debug.LogWarning("JizoAltar: a cena não tem DialogBox; o altar salva sem falar.", this);
        }

        // Salvar é fotografar o ninja agora (Snapshot) e guardar em dois lugares: na partida, para o renascer, e no disco,
        // para o "Continuar" do menu. A partida vem primeiro, para uma falha do disco não tirar o save do renascer.
        public override void Interact(PlayerController player)
        {
            var data = Snapshot(player);
            RunProgress.Save(data);
            try
            {
                SaveFile.Write(data);
            }
            // Sem disco, o save da partida ainda vale para renascer; o menu é que não vai achá-lo.
            catch (System.Exception e) when (e is System.IO.IOException || e is System.UnauthorizedAccessException)
            {
                Debug.LogError("JizoAltar: o save não foi gravado: " + e.Message, this);
            }
            player.RefillOnigiris();
            if (dialog == null)
                return;
            listener = player;
            player.enabled = false;
            dialog.Finished += OnFinished;
            dialog.Begin(new[] { new DialogLine(Speaker.Npc, savedLine) }, speakerName, portrait);
        }

        void OnFinished()
        {
            dialog.Finished -= OnFinished;
            if (listener != null)
                listener.enabled = true;
            listener = null;
        }

        static SaveData Snapshot(PlayerController player)
        {
            var slots = new List<string>();
            for (int slot = 0; slot < player.Equipment.Capacity; slot++)
                if (player.Equipment[slot] != null)
                    slots.Add(player.Equipment[slot].name);
            return new SaveData
            {
                name = RunProgress.PlayerName,
                weapon = player.Weapon.name,
                weaponLevel = player.Forge.Level(player.Weapon),
                coins = player.Wallet.Coins,
                // Na ordem dos espaços: o save não guarda qual entrou primeiro.
                equipment = slots.ToArray(),
                amulets = player.Amulets.Select(a => a.name).ToArray(),
                powers = RunProgress.Powers.SavedPowers(),
                attackPower = RunProgress.Powers.Attack.ToString(),
                // O santuário fica entre um mundo e o seguinte: "Continuar" sai dele para o mundo que vem, contado de 1.
                world = WorldProgress.Current(RunProgress.Defeated(Guardian.Fujin), RunProgress.Defeated(Guardian.Raijin)) + 1,
            };
        }
    }
}
