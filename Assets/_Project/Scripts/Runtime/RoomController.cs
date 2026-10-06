using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Tranca a sala até o último monge filho morrer (design, seção 3).
    public class RoomController : MonoBehaviour
    {
        [SerializeField] GameObject door;
        // Precisa estar neste mesmo objeto: o OnTriggerEnter2D só chega aqui para colliders deste objeto.
        [SerializeField] Collider2D exitTrigger;
        [SerializeField] Transform entryPoint;
        [SerializeField] AudioClip music;
        // Nome mostrado na passagem (tabela da seção 3 do design). Vazio no tribunal e no prólogo: sem nome na tela.
        [SerializeField] string displayName;

        public event Action Exited;
        // A sala foi limpa: o painel de controles da primeira sala some com ela (design, seção 3).
        public event Action Cleared;
        public Transform EntryPoint => entryPoint;
        public string DisplayName => displayName;
        // Cada sala diz a própria música (design, seção 7); o GameFlow toca ao entrar.
        public AudioClip Music => music;

        RoomState state;
        // O ninja tem dois colliders (pés e corpo): sem a trava, a saída dispararia duas vezes e pularia uma sala.
        bool exited;

        void Awake()
        {
            var monks = GetComponentsInChildren<MonkBrain>(true);
            state = new RoomState(monks.Length);
            state.Cleared += Open;
            foreach (var monk in monks)
                monk.Died += state.RegisterEnemyDeath;

            if (exitTrigger != null)
                exitTrigger.enabled = false;
        }

        void Start()
        {
            // Sala vazia nasce concluída sem disparar Cleared, porque ninguém assinou o evento dentro do construtor.
            if (state.IsCleared)
                Open();
        }

        void Open()
        {
            if (door != null)
                door.SetActive(false);
            if (exitTrigger != null)
                exitTrigger.enabled = true;
            Cleared?.Invoke();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // Só o ninja troca de sala; um monge empurrado contra a saída não.
            if (exited || other.attachedRigidbody == null || other.attachedRigidbody.GetComponent<PlayerController>() == null)
                return;

            exited = true;
            Exited?.Invoke();
        }
    }
}
