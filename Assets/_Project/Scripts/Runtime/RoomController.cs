using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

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
        // O texto que montou a sala: dele sai a grade do caminho dos inimigos (design, seção 8). Uma grade
        // gravada pronta no prefab seria uma cópia do texto, e ficaria velha na primeira sala remontada.
        [SerializeField] TextAsset layoutText;

        public event Action Exited;

        // O GameFlow encaixa as salas do mundo pelo texto de cada uma antes de criá-las (MU-07).
        public TextAsset LayoutText => layoutText;
        public Transform EntryPoint => entryPoint;
        // Cada sala diz a própria música (design, seção 7); o GameFlow toca ao entrar.
        public AudioClip Music => music;

        RoomLayout layout;
        bool[,] propTiles;
        bool[,] crossingTiles;
        RoomState state;
        // O ninja tem dois colliders (pés e corpo): sem a trava, a saída dispararia duas vezes e pularia uma sala.
        bool exited;

        void Awake()
        {
            if (layoutText != null)
                layout = RoomLayout.Parse(layoutText.text);
            propTiles = PropTiles(transform);
            crossingTiles = CrossingTiles(transform);
            // Todo inimigo comum conta: a porta só abre com o atirador, o tanque e o explosivo mortos também.
            var enemies = GetComponentsInChildren<EnemyBrain>(true);
            state = new RoomState(enemies.Length);
            state.Cleared += Open;
            foreach (var enemy in enemies)
                enemy.Died += state.RegisterEnemyDeath;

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
        }

        // Os pontos do caminho, do monge ao ninja, em coordenadas do mundo; vazio sem texto ou sem caminho.
        public List<Vector2> Path(Vector2 from, Vector2 to)
        {
            var points = new List<Vector2>();
            if (layout == null)
                return points;
            // Por tile: com a grade dos cantos, o penhasco e a água também bloqueiam (design, seção 8), e os adereços
            // da lista bloqueiam onde o colisor deles toca. Sem isso, o monge empurraria o pilar no caminho reto.
            // A água debaixo da ponte e das pedras (MU-04) não bloqueia.
            var cells = GridPath.Find((c, r) => (layout.Blocks(c, r) && !crossingTiles[c, r]) || propTiles[c, r], RoomLayout.Width, RoomLayout.Height, CellOf(from), CellOf(to));
            foreach (var cell in cells)
                points.Add(transform.TransformPoint(new Vector3(cell.Column - RoomLayout.Width / 2 + 0.5f, RoomLayout.Height / 2 - cell.Row, 0f)));
            return points;
        }

        // Os tiles que algum colisor sólido de adereço toca, lidos dos colisores da sala montada, que são os mesmos
        // que seguram o ninja: o texto só tem o pixel do pé, e não a largura de cada arte. O RoomBuilder confere os
        // inimigos por aqui também.
        public static bool[,] PropTiles(Transform room)
        {
            var tiles = new bool[RoomLayout.Width, RoomLayout.Height];
            var props = room.Find("Props");
            if (props == null)
                return tiles;
            foreach (var collider in props.GetComponentsInChildren<BoxCollider2D>(true))
            {
                if (!collider.enabled || collider.isTrigger)
                    continue;
                // Pela caixa local do colisor, e não pelo bounds: o bounds só existe com a física rodando.
                var t = collider.transform;
                Vector2 a = room.InverseTransformPoint(t.TransformPoint(collider.offset - collider.size / 2f));
                Vector2 b = room.InverseTransformPoint(t.TransformPoint(collider.offset + collider.size / 2f));
                foreach (var (column, row) in RoomLayout.TilesUnder(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)))
                    tiles[column, row] = true;
            }
            return tiles;
        }

        // Os tiles de água que uma passagem cobre, lidos do tilemap Crossing da sala montada, que é o mesmo que deixa o
        // ninja passar: o texto só tem o pixel do pé da ponte, e não a largura dela.
        public static bool[,] CrossingTiles(Transform room)
        {
            var tiles = new bool[RoomLayout.Width, RoomLayout.Height];
            var crossing = room.Find("Grid/Crossing");
            var tilemap = crossing != null ? crossing.GetComponent<Tilemap>() : null;
            if (tilemap == null)
                return tiles;
            // A célula (x, y) do tilemap é a coluna x + 10 e a linha 5 - y do texto (RoomBuilder.Cell).
            foreach (var cell in tilemap.cellBounds.allPositionsWithin)
            {
                int column = cell.x + RoomLayout.Width / 2, row = RoomLayout.Height / 2 - cell.y;
                if (tilemap.HasTile(cell) && column >= 0 && row >= 0 && column < RoomLayout.Width && row < RoomLayout.Height)
                    tiles[column, row] = true;
            }
            return tiles;
        }

        // A mesma conta do RoomBuilder: coluna e linha do texto, com a sala centrada na origem e o Grid meio tile abaixo.
        GridCell CellOf(Vector2 world)
        {
            Vector2 local = transform.InverseTransformPoint(world);
            int column = Mathf.Clamp(Mathf.FloorToInt(local.x) + RoomLayout.Width / 2, 0, RoomLayout.Width - 1);
            int row = Mathf.Clamp(RoomLayout.Height / 2 - Mathf.RoundToInt(local.y), 0, RoomLayout.Height - 1);
            return new GridCell(column, row);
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
