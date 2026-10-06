using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Marca de aviso no chão (design, seção 6): mostra exatamente a área que o golpe vai acertar.
    // Malha gerada em coordenadas de mundo, com material sem luz 2D, para o aviso não apagar no tom índigo.
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class GroundMark : MonoBehaviour
    {
        // Uma cor só para todos os avisos: laranja, que se destaca do índigo do volume. Dona única desta cor.
        public static readonly Color WarningColor = new Color(1f, 0.55f, 0.15f, 0.5f);

        [SerializeField] int segments = 32;

        Mesh mesh;
        MeshRenderer meshRenderer;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<int> triangles = new List<int>();
        readonly List<Color> colors = new List<Color>();

        void Awake()
        {
            mesh = new Mesh { name = "GroundMark" };
            mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = mesh;
            meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.enabled = false;
        }

        // Setor do corte: o mesmo centro, raio e ângulo que o SlashArc usa para acertar.
        public void ShowSector(Vector2 center, Vector2 direction, float radius, float angle)
        {
            Begin();
            AddVertex(center);
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            for (int i = 0; i <= segments; i++)
            {
                float a = (baseAngle + Mathf.Lerp(-angle / 2f, angle / 2f, (float)i / segments)) * Mathf.Deg2Rad;
                AddVertex(center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
                if (i > 0)
                    AddTriangle(0, i, i + 1);
            }
            Finish();
        }

        // Polígono convexo (a faixa da investida): leque a partir do primeiro ponto.
        public void ShowPolygon(IList<Vector2> points)
        {
            Begin();
            foreach (var p in points)
                AddVertex(p);
            for (int i = 1; i < points.Count - 1; i++)
                AddTriangle(0, i, i + 1);
            Finish();
        }

        // Anel da onda de choque: a faixa entre os dois raios é exatamente onde ela acerta.
        public void ShowRing(Vector2 center, float innerRadius, float outerRadius)
        {
            Begin();
            for (int i = 0; i <= segments; i++)
            {
                float a = 2f * Mathf.PI * i / segments;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                AddVertex(center + dir * innerRadius);
                AddVertex(center + dir * outerRadius);
                if (i > 0)
                {
                    int b = i * 2;
                    AddTriangle(b - 2, b - 1, b + 1);
                    AddTriangle(b - 2, b + 1, b);
                }
            }
            Finish();
        }

        public void Hide()
        {
            if (meshRenderer != null)
                meshRenderer.enabled = false;
        }

        void Begin()
        {
            vertices.Clear();
            triangles.Clear();
            colors.Clear();
        }

        // Os pontos chegam em mundo; a malha é local ao objeto, que anda junto com o Oni.
        void AddVertex(Vector2 world)
        {
            vertices.Add(transform.InverseTransformPoint(world));
            colors.Add(WarningColor);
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
