using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Marca de aviso no chão (design, seção 6): o contorno fino e opaco exatamente da área que o golpe vai
    // acertar, sem mancha parada por dentro. A mancha translúcida de antes ficava bege no chão escuro e parecia
    // um rastro (conferência do Lote 11). Por dentro do contorno vai só o que mostra o tempo: no arco, um
    // preenchimento que cresce do corpo até a borda e enche quando o golpe sai; na investida, setas correndo.
    // Malha gerada em coordenadas de mundo, com material sem luz 2D, para o aviso não apagar no tom índigo.
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class GroundMark : MonoBehaviour
    {
        // Uma cor só para todos os avisos: laranja, que se destaca do índigo do volume. Dona única desta cor.
        // Mais avermelhada e saturada do que o laranja que se quer ver: o SpiritVolume multiplica por um filtro
        // azulado e tira 20% da saturação de tudo, e o laranja (1; 0,55; 0,15) chegava à tela bege, como
        // (158, 129, 105) (medido em 2026-10-07).
        public static readonly Color WarningColor = new Color(1f, 0.45f, 0.05f, 1f);

        [SerializeField] int segments = 32;
        // 2 px a 16 px por unidade: com 1 px, a 320x180, o contorno quase some.
        [SerializeField] float outlineWidth = 0.125f;
        // O preenchimento se mexe, então não fica como mancha parada; meio opaco, para o chão aparecer embaixo.
        [SerializeField] float fillAlpha = 0.55f;
        [Header("Setas da investida (design, seção 6)")]
        // Da largura da faixa e opacas: as setas de 7 px sobre a faixa laranja viravam rabiscos.
        [SerializeField] float arrowSpacingPerWidth = 1.3f;
        [SerializeField] float arrowSpeed = 4f;

        // O conjunto de arte não tem seta: ela é desenhada aqui, em pixels, na cor dos avisos.
        static Sprite arrowSprite;
        readonly List<SpriteRenderer> arrows = new List<SpriteRenderer>();
        Vector2 arrowStart, arrowDirection;
        float arrowLength, arrowWidth;

        Mesh mesh;
        MeshRenderer meshRenderer;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<int> triangles = new List<int>();
        readonly List<Color> colors = new List<Color>();

        // O arco que enche: guardado para redesenhar a cada quadro enquanto o aviso dura.
        bool sectorActive;
        Vector2 sectorCenter, sectorDirection;
        float sectorRadius, sectorAngle, sectorStart, sectorDuration;

        void Awake()
        {
            mesh = new Mesh { name = "GroundMark" };
            mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = mesh;
            meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.enabled = false;
        }

        // Arco do corte: o mesmo centro, raio e ângulo que o SlashArc usa para acertar. O preenchimento leva
        // a duração do aviso para chegar à borda: quando enche, o golpe sai.
        public void ShowSector(Vector2 center, Vector2 direction, float radius, float angle, float duration)
        {
            sectorActive = true;
            sectorCenter = center;
            sectorDirection = direction;
            sectorRadius = radius;
            sectorAngle = angle;
            sectorStart = Time.time;
            sectorDuration = Mathf.Max(0.01f, duration);
            DrawSector();
        }

        // O círculo do explosivo e dos raios (design, seção 6): o mesmo preenchimento que enche, em volta toda.
        public void ShowCircle(Vector2 center, float radius, float duration) =>
            ShowSector(center, Vector2.right, radius, 360f, duration);

        // Polígono convexo (a faixa da investida): só o contorno; o que corre por dentro são as setas.
        public void ShowPolygon(IList<Vector2> points) => ShowPolygons(new[] { points });

        // Vários polígonos de uma vez (as linhas do leque de fogo): um aviso só, com o contorno de cada um.
        public void ShowPolygons(IList<IList<Vector2>> polygons)
        {
            sectorActive = false;
            Begin();
            foreach (var points in polygons)
                AddOutline(points, true);
            Finish();
        }

        public void Hide()
        {
            sectorActive = false;
            if (meshRenderer != null)
                meshRenderer.enabled = false;
            arrowLength = 0f;
            foreach (var arrow in arrows)
                arrow.enabled = false;
        }

        // Setas correndo dentro da faixa, no sentido da corrida, da largura dela, enquanto o aviso dura.
        public void ShowArrows(Vector2 start, Vector2 direction, float length, float width)
        {
            arrowStart = start;
            arrowDirection = direction.normalized;
            arrowLength = length;
            arrowWidth = width;
        }

        void Update()
        {
            if (sectorActive)
                DrawSector();
            UpdateArrows();
        }

        void DrawSector()
        {
            float progress = Mathf.Clamp01((Time.time - sectorStart) / sectorDuration);
            float baseAngle = Mathf.Atan2(sectorDirection.y, sectorDirection.x) * Mathf.Rad2Deg;
            Begin();
            // O preenchimento: o mesmo setor, com o raio crescendo do corpo até a borda.
            var fill = new Color(WarningColor.r, WarningColor.g, WarningColor.b, fillAlpha);
            int first = vertices.Count;
            AddVertex(sectorCenter, fill);
            for (int i = 0; i <= segments; i++)
            {
                float a = (baseAngle + Mathf.Lerp(-sectorAngle / 2f, sectorAngle / 2f, (float)i / segments)) * Mathf.Deg2Rad;
                AddVertex(sectorCenter + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sectorRadius * progress, fill);
                if (i > 0)
                    AddTriangle(first, first + i, first + i + 1);
            }
            // O contorno: o centro, o arco inteiro e de volta ao centro; no círculo, só a volta, sem o traço até o centro.
            var outline = new List<Vector2>();
            if (sectorAngle < 360f)
                outline.Add(sectorCenter);
            for (int i = 0; i <= segments; i++)
            {
                float a = (baseAngle + Mathf.Lerp(-sectorAngle / 2f, sectorAngle / 2f, (float)i / segments)) * Mathf.Deg2Rad;
                outline.Add(sectorCenter + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sectorRadius);
            }
            AddOutline(outline, true);
            Finish();
        }

        void UpdateArrows()
        {
            if (arrowLength <= 0f)
                return;
            float spacing = arrowWidth * arrowSpacingPerWidth;
            int count = Mathf.CeilToInt(arrowLength / spacing);
            while (arrows.Count < count)
                arrows.Add(CreateArrow());
            float offset = Mathf.Repeat(Time.time * arrowSpeed, spacing);
            float angle = Mathf.Atan2(arrowDirection.y, arrowDirection.x) * Mathf.Rad2Deg;
            // O desenho tem 7 px de altura (7/16 de unidade): a escala leva a seta à largura da faixa.
            float scale = arrowWidth / (7f / 16f);
            for (int i = 0; i < arrows.Count; i++)
            {
                float along = offset + i * spacing;
                bool inside = i < count && along <= arrowLength;
                arrows[i].enabled = inside;
                if (!inside)
                    continue;
                arrows[i].transform.position = arrowStart + arrowDirection * along;
                arrows[i].transform.rotation = Quaternion.Euler(0f, 0f, angle);
                arrows[i].transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        SpriteRenderer CreateArrow()
        {
            var go = new GameObject("Arrow");
            go.transform.SetParent(transform, false);
            var arrow = go.AddComponent<SpriteRenderer>();
            arrow.sprite = ArrowSprite();
            // O mesmo material da marca: sem luz 2D, para a seta não apagar no tom índigo.
            arrow.sharedMaterial = meshRenderer.sharedMaterial;
            arrow.sortingLayerID = meshRenderer.sortingLayerID;
            arrow.sortingOrder = meshRenderer.sortingOrder + 1;
            arrow.color = WarningColor;
            return arrow;
        }

        // Um ">" de 7x7 px, apontando para a direita; a cor vem do SpriteRenderer.
        static Sprite ArrowSprite()
        {
            if (arrowSprite != null)
                return arrowSprite;
            const int size = 7;
            var texture = new Texture2D(size, size) { filterMode = FilterMode.Point };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    // A ponta fica à direita, na linha do meio; as pontas de cima e de baixo recuam para a esquerda.
                    int fromMiddle = Mathf.Abs(y - size / 2);
                    bool on = x >= size - 3 - fromMiddle && x <= size - 2 - fromMiddle;
                    texture.SetPixel(x, y, on ? Color.white : Color.clear);
                }
            texture.Apply();
            arrowSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
            return arrowSprite;
        }

        void Begin()
        {
            vertices.Clear();
            triangles.Clear();
            colors.Clear();
        }

        // Uma faixa fina em volta do caminho dos pontos: cada lado vira um retângulo da largura do contorno.
        void AddOutline(IList<Vector2> points, bool closed)
        {
            int count = closed ? points.Count : points.Count - 1;
            for (int i = 0; i < count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                Vector2 along = b - a;
                if (along.sqrMagnitude < 1e-8f)
                    continue;
                Vector2 side = new Vector2(-along.y, along.x).normalized * (outlineWidth / 2f);
                // Os cantos se cobrem meio contorno para não abrir fresta nas quinas.
                Vector2 grow = along.normalized * (outlineWidth / 2f);
                int v = vertices.Count;
                AddVertex(a - grow + side, WarningColor);
                AddVertex(a - grow - side, WarningColor);
                AddVertex(b + grow - side, WarningColor);
                AddVertex(b + grow + side, WarningColor);
                AddTriangle(v, v + 1, v + 2);
                AddTriangle(v, v + 2, v + 3);
            }
        }

        // Os pontos chegam em mundo; a malha é local ao objeto, que anda junto com quem avisa.
        void AddVertex(Vector2 world, Color color)
        {
            vertices.Add(transform.InverseTransformPoint(world));
            colors.Add(color);
        }

        // O material de sprite não descarta faces (Cull Off), então a ordem dos pontos do triângulo não importa.
        void AddTriangle(int a, int b, int c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        void Finish()
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            meshRenderer.enabled = true;
        }
    }
}
