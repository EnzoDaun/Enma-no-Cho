using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.EditorTools
{
    // Monta cada prefab de sala a partir do texto ao lado dele (design, seção 8): Room1.txt -> Room1.prefab.
    // Rodar de novo refaz tudo do texto sem duplicar: os tilemaps são limpos e o contêiner de adereços,
    // que é só do construtor, é recriado. Retoque à mão nos tilemaps se perde aqui.
    static class RoomBuilder
    {
        const string RoomsFolder = "Assets/_Project/Prefabs/Rooms";
        const string Tiles = "Assets/_Project/Art/NinjaAdventure/Tiles/";
        const string Props = "Assets/_Project/Prefabs/Props/";

        // Peças do anel de parede da TilesetWallSimple; não há canto interno, então quina côncava usa um lado.
        static readonly Dictionary<string, string> WallPieces = new Dictionary<string, string>
        {
            { "T", "WallT" }, { "B", "WallB" }, { "L", "WallL" }, { "R", "WallR" },
            { "TL", "WallTL" }, { "TR", "WallTR" }, { "BL", "WallBL" }, { "BR", "WallBR" },
        };

        static readonly Dictionary<TileKind, string> PropPrefabs = new Dictionary<TileKind, string>
        {
            { TileKind.Pillar, "Pillar" }, { TileKind.Statue, "Statue" },
            { TileKind.SpiritFlame, "SpiritFlame" }, { TileKind.Lantern, "Lantern" },
            { TileKind.LanceChest, "LanceChest" }, { TileKind.SaiChest, "SaiChest" },
        };

        [MenuItem("Enma/Montar salas")]
        public static void BuildAll()
        {
            // Em Play, gravar prefab e cena registraria o estado do jogo rodando, e não o do texto.
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Enma: saia do Play Mode antes de montar as salas.");
                return;
            }
            foreach (var textPath in Directory.GetFiles(RoomsFolder, "*.txt"))
                Build(textPath.Replace('\\', '/'));
            AssetDatabase.SaveAssets();
            CheckWorlds();
            PlaceWorld();
        }

        // Todo mundo em asset tem de se encaixar, e não só o da cena aberta: o Mundo 2 só entra na cena no MU-07, e
        // um encaixe errado nele só apareceria lá.
        static void CheckWorlds()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:WorldDefinition"))
            {
                var world = AssetDatabase.LoadAssetAtPath<WorldDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                try
                {
                    WorldLayout.Place(world.Rooms.Select(r => RoomLayout.Parse(File.ReadAllText($"{RoomsFolder}/{r.name}.txt"))).ToList());
                }
                catch (System.FormatException error)
                {
                    Debug.LogError($"Enma: o mundo {world.name} não se encaixa: {error.Message}");
                }
            }
        }

        public static void Build(string textPath)
        {
            string name = Path.GetFileNameWithoutExtension(textPath);
            string prefabPath = $"{RoomsFolder}/{name}.prefab";
            RoomLayout layout;
            try
            {
                layout = RoomLayout.Parse(File.ReadAllText(textPath));
            }
            catch (System.FormatException error)
            {
                Debug.LogError($"Enma: {name}.txt não foi montado: {error.Message}");
                return;
            }

            // Com a grade dos cantos, as peças saem antes de mexer no prefab: tile sem peça recusa a sala inteira.
            TileBase[,] cornerTiles = null;
            if (layout.HasCorners && !CornerTiles(name, layout, WorldArt(prefabPath), out cornerTiles))
                return;

            // Sala nova (sala do baú, Sala 3, sala segura) nasce só com o controlador; o resto vem do texto.
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            {
                var fresh = new GameObject(name);
                fresh.AddComponent<RoomController>();
                PrefabUtility.SaveAsPrefabAsset(fresh, prefabPath);
                Object.DestroyImmediate(fresh);
            }

            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var grid = Child(root.transform, "Grid", new Vector3(0f, -0.5f, 0f));
                if (grid.GetComponent<Grid>() == null)
                    grid.gameObject.AddComponent<Grid>();
                var floor = TilemapIn(grid, "Floor", "Default", -10, false);
                var walls = TilemapIn(grid, "Walls", "Wall", -5, true);
                var water = TilemapIn(grid, "Water", "Wall", -6, true);
                floor.ClearAllTiles();
                walls.ClearAllTiles();
                water.ClearAllTiles();
                // A água debaixo de uma passagem (MU-04): a mesma peça, sem colisor, para andar por cima. Só na sala
                // que tem passagem: um tilemap vazio nas outras mudaria o prefab de todas.
                var crossed = CrossedTiles(layout);
                Tilemap crossing = null;
                if (crossed.Count > 0)
                {
                    crossing = TilemapIn(grid, "Crossing", "Default", -6, false);
                    crossing.ClearAllTiles();
                }
                else if (grid.Find("Crossing") != null)
                    Object.DestroyImmediate(grid.Find("Crossing").gameObject);

                var floorTile = Load<TileBase>(Tiles + "Floor.asset");
                for (int row = 0; row < RoomLayout.Height; row++)
                {
                    for (int column = 0; column < RoomLayout.Width; column++)
                    {
                        var cell = Cell(column, row);
                        var kind = layout[column, row];
                        if (cornerTiles != null)
                        {
                            // A água e o penhasco bloqueiam pelo tilemap com colisor, como o RoomLayout.Blocks.
                            var target = TouchesWater(layout, column, row) ? (crossed.Contains((column, row)) ? crossing : water)
                                : OnRock(layout, column, row) ? walls : floor;
                            target.SetTile(cell, cornerTiles[column, row]);
                        }
                        else if (kind == TileKind.Wall)
                            walls.SetTile(cell, WallTile(layout, column, row));
                        else if (kind == TileKind.Water)
                            water.SetTile(cell, WaterTile(name, layout, column, row));
                        else
                            floor.SetTile(cell, floorTile);
                    }
                }

                if (cornerTiles != null)
                {
                    SolidParts(walls, (c, r) => OnRock(layout, c, r) && !TouchesWater(layout, c, r), layout.RockParts);
                    SolidParts(water, (c, r) => TouchesWater(layout, c, r) && !crossed.Contains((c, r)), layout.WaterParts);
                }
                BuildProps(root.transform, layout);
                BuildBorder(root.transform, layout);
                var controller = root.GetComponent<RoomController>();
                var so = new SerializedObject(controller);
                so.FindProperty("door").objectReferenceValue = DoorAt(root.transform, "Door", layout.Exit);
                DoorAt(root.transform, "BackDoor", layout.Entrance);
                so.FindProperty("exitTrigger").objectReferenceValue = ExitTrigger(root, layout.Exit);
                so.FindProperty("entryPoint").objectReferenceValue = EntryPoint(root.transform, layout.Entrance);
                // O caminho dos inimigos lê o mesmo texto que montou a sala.
                so.FindProperty("layoutText").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(textPath);
                so.ApplyModifiedPropertiesWithoutUndo();

                CheckStandingOnFloor(name, root.transform, layout);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Debug.Log($"Enma: {name} montada de {name}.txt");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // A peça de cada tile de uma sala com a grade dos cantos (design, seção 8): a da água onde algum canto é água,
        // a do penhasco no resto. Falso, com o erro no console, quando o tileset não tem a peça de algum tile.
        static bool CornerTiles(string room, RoomLayout layout, string art, out TileBase[,] tiles)
        {
            tiles = new TileBase[RoomLayout.Width, RoomLayout.Height];
            try
            {
                // Sala com tileset só (a Arena do Fujin, design, seção 3): todo tile sai dele, como a água, com '~'
                // embaixo; a nuvem bloqueia pelo mesmo tilemap da água.
                if (layout.Tileset != null)
                {
                    string only = $"Assets/_Project/Art/{layout.Tileset}/";
                    var single = Tileset(only);
                    for (int row = 0; row < RoomLayout.Height; row++)
                        for (int column = 0; column < RoomLayout.Width; column++)
                            tiles[column, row] = PieceTile(only, single.Piece((x, y) => layout.Water(x, y) ? 0 : 1, column, row));
                    return true;
                }

                // O santuário e a margem do final dizem a própria arte (SA-01, SF-03); as salas dos mundos usam a do mundo.
                string cliffFolder = layout.CliffTileset != null ? $"Assets/_Project/Art/{layout.CliffTileset}/" : art + "Terrain/";
                string waterFolder = layout.WaterTileset != null ? $"Assets/_Project/Art/{layout.WaterTileset}/" : art + "Water/";
                var cliff = Tileset(cliffFolder);
                CornerTileset lake = null, stones = null;
                for (int row = 0; row < RoomLayout.Height; row++)
                {
                    for (int column = 0; column < RoomLayout.Width; column++)
                    {
                        if (TouchesWater(layout, column, row))
                        {
                            lake ??= Tileset(waterFolder);
                            // No meta.json da água, o lower (0) é a água.
                            tiles[column, row] = PieceTile(waterFolder, lake.Piece((x, y) => layout.Water(x, y) ? 0 : 1, column, row));
                        }
                        else if (layout.PathTile(column, row))
                        {
                            string pathFolder = $"Assets/_Project/Art/{layout.PathTileset}/";
                            stones ??= Tileset(pathFolder);
                            // No meta.json do caminho, o upper (1) é o caminho, e o lower, o cascalho.
                            tiles[column, row] = PieceTile(pathFolder, stones.Piece((x, y) => layout.Path(x, y) ? 1 : 0, column, row));
                        }
                        else
                            tiles[column, row] = PieceTile(cliffFolder, cliff.Piece(layout.Terrain, column, row));
                    }
                }
                return true;
            }
            catch (System.FormatException error)
            {
                Debug.LogError($"Enma: {room}.txt não foi montado: {error.Message}");
                return false;
            }
        }

        static bool TouchesWater(RoomLayout layout, int column, int row) =>
            layout.HasCorners && (layout.Water(column, row) || layout.Water(column + 1, row) || layout.Water(column, row + 1) || layout.Water(column + 1, row + 1));

        // Algum canto de planalto ou de parede: o tile é rocha e bloqueia.
        static bool OnRock(RoomLayout layout, int column, int row)
        {
            for (int y = row; y <= row + 1; y++)
                for (int x = column; x <= column + 1; x++)
                    if (layout.Terrain(x, y) != RoomLayout.Ground)
                        return true;
            return false;
        }

        // O mundo é o asset que lista a sala, e a pasta da arte dele tem o mesmo nome (World1 -> Art/World1).
        // shortcut: sala fora de qualquer mundo (a sala de teste) monta com o Mundo 1; dar um mundo a ela se um dia
        // houver sala de teste de outro mundo.
        static string WorldArt(string prefabPath)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:WorldDefinition"))
            {
                var world = AssetDatabase.LoadAssetAtPath<WorldDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var room in world.Rooms)
                    if (room != null && AssetDatabase.GetAssetPath(room) == prefabPath)
                        return $"Assets/_Project/Art/{world.name}/";
            }
            return "Assets/_Project/Art/World1/";
        }

        [System.Serializable] class MetaPiece { public int k; public MetaPattern pattern; }
        [System.Serializable] class MetaPattern { public int[] row_0, row_1, row_2, row_3; }
        [System.Serializable] class MetaPieces { public MetaPiece[] pieces; }

        // O meta.json da arte própria é uma lista na raiz, e o JsonUtility só lê objeto: a lista ganha um nome.
        static CornerTileset Tileset(string folder)
        {
            var meta = AssetDatabase.LoadAssetAtPath<TextAsset>(folder + "meta.json");
            if (meta == null)
                throw new System.FormatException($"falta o tileset {folder}meta.json");
            var pieces = JsonUtility.FromJson<MetaPieces>("{\"pieces\":" + meta.text + "}").pieces;
            var patterns = new int[pieces.Length][];
            foreach (var piece in pieces)
            {
                var p = piece.pattern;
                patterns[piece.k] = new[] { p.row_0, p.row_1, p.row_2, p.row_3 }.SelectMany(r => r).ToArray();
            }
            return new CornerTileset(patterns);
        }

        // A peça k é o tNN.png com NN = k; o Tile dela fica ao lado, criado na primeira montagem.
        static TileBase PieceTile(string folder, int k)
        {
            string path = $"{folder}t{k:00}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile != null)
                return tile;
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = Load<Sprite>($"{folder}t{k:00}.png");
            tile.colliderType = Tile.ColliderType.Grid;
            AssetDatabase.CreateAsset(tile, path);
            return tile;
        }

        // Coluna e linha do texto (linha 0 em cima) -> célula do tilemap, com a sala centrada na origem.
        static Vector3Int Cell(int column, int row) => new Vector3Int(column - RoomLayout.Width / 2, RoomLayout.Height / 2 - row, 0);

        // Centro da célula em coordenadas da sala; o Grid fica meio tile abaixo, como nas salas da Tarefa 17.
        static Vector2 CellCenter(int column, int row) => new Vector2(column - RoomLayout.Width / 2 + 0.5f, RoomLayout.Height / 2 - row);

        static TileBase WallTile(RoomLayout layout, int column, int row)
        {
            // A porta conta como parede: senão a parede acima de uma porta lateral viraria peça de topo.
            bool Open(int c, int r)
            {
                if (c < 0 || r < 0 || c >= RoomLayout.Width || r >= RoomLayout.Height)
                    return false;
                var k = layout[c, r];
                return k != TileKind.Wall && k != TileKind.Entrance && k != TileKind.Exit;
            }

            string piece = Open(column, row + 1) ? "T"
                : Open(column, row - 1) ? "B"
                : Open(column + 1, row) ? "L"
                : Open(column - 1, row) ? "R"
                : Open(column + 1, row + 1) ? "TL"
                : Open(column - 1, row + 1) ? "TR"
                : Open(column + 1, row - 1) ? "BL"
                : Open(column - 1, row - 1) ? "BR"
                : null;
            return piece != null ? Load<TileBase>(Tiles + WallPieces[piece] + ".asset") : SolidWall();
        }

        // A peça vem do WaterAutotile (design, seção 7). Formato sem peça na folha fica sem água e é acusado no
        // console com a célula, como o inimigo fora do chão: uma peça qualquer ali voltaria a parecer terra solta.
        static TileBase WaterTile(string room, RoomLayout layout, int column, int row)
        {
            bool IsWater(int c, int r) => c >= 0 && r >= 0 && c < RoomLayout.Width && r < RoomLayout.Height && layout[c, r] == TileKind.Water;
            try
            {
                return Load<TileBase>(Tiles + "Water/TilesetWater_" + WaterAutotile.Piece(IsWater, column, row) + ".asset");
            }
            catch (System.FormatException error)
            {
                Debug.LogError($"Enma: em {room}, {error.Message}");
                return null;
            }
        }

        // Parede sem chão em volta: escura e só com colisão. Vazia, ela mostraria o azul do fundo da câmera.
        static TileBase SolidWall()
        {
            string path = Tiles + "WallSolid.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile != null)
                return tile;
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = Load<Sprite>(Tiles + "Water/TilesetWater_c13_r5.asset", true);
            tile.color = new Color(0.07f, 0.06f, 0.09f, 1f);
            tile.colliderType = Tile.ColliderType.Grid;
            AssetDatabase.CreateAsset(tile, path);
            return tile;
        }

        // Marca no chão: acima do tilemap do chão (-10) e debaixo de quem anda (0, ordenado pelo pé). Por cima de
        // outro adereço: à frente dele, que tem o mesmo pé. Passagem: acima da água (-6) e da parede (-5), e
        // debaixo de todo adereço de pé e de quem anda por cima dela. O desenho 'sobre' (a margem molhada) fica na
        // mesma altura da passagem, mas a água debaixo dele continua bloqueando.
        const int GroundMarkOrder = -9;
        const int OverOrder = 1;
        const int CrossingOrder = -4;
        const int OverlayOrder = -4;

        // Os tiles que a tela de cada passagem cobre (MU-04): a largura vem da arte, e não do texto.
        static HashSet<(int, int)> CrossedTiles(RoomLayout layout)
        {
            var tiles = new HashSet<(int, int)>();
            foreach (var p in layout.Props)
            {
                if (p.Layer != PropLayer.Crossing)
                    continue;
                var sprite = Load<GameObject>($"{Props}{p.Art}.prefab").GetComponent<SpriteRenderer>().sprite;
                var (x, y) = RoomLayout.PixelToRoom(p.X, p.Y);
                Vector2 size = sprite.rect.size / sprite.pixelsPerUnit;
                // Espelhada, a tela vira em volta do pivô: a esquerda passa a ficar a (largura - pivô) dele.
                float pivotX = (p.Mirrored ? sprite.rect.width - sprite.pivot.x : sprite.pivot.x) / sprite.pixelsPerUnit;
                float left = x - pivotX, bottom = y - sprite.pivot.y / sprite.pixelsPerUnit;
                foreach (var tile in RoomLayout.TilesUnder(left, bottom, left + size.x, bottom + size.y))
                    tiles.Add(tile);
            }
            return tiles;
        }

        class WantedProp
        {
            public GameObject Prefab;
            public Vector2 Position;
            public bool Mirrored;
            public PropLayer Layer;
        }

        static void BuildProps(Transform room, RoomLayout layout)
        {
            var wanted = new List<WantedProp>();
            for (int row = 0; row < RoomLayout.Height; row++)
            {
                for (int column = 0; column < RoomLayout.Width; column++)
                {
                    if (!PropPrefabs.TryGetValue(layout[column, row], out var prefabName))
                        continue;
                    // Pivô nos pés: o adereço fica de pé na base da célula.
                    wanted.Add(new WantedProp { Prefab = Load<GameObject>(Props + prefabName + ".prefab"), Position = CellCenter(column, row) + new Vector2(0f, -0.5f) });
                }
            }

            // A lista do texto (design, seção 8): o prefab tem o caminho da arte, e a posição é o pixel da cena.
            foreach (var p in layout.Props)
            {
                var prefab = Load<GameObject>($"{Props}{p.Art}.prefab");
                var (x, y) = RoomLayout.PixelToRoom(p.X, p.Y);
                var position = new Vector2(x, y);
                if (p.Layer == PropLayer.Ground)
                {
                    // A marca no chão vem pelo centro do desenho; o pivô é o pé, como em todo adereço.
                    var sprite = prefab.GetComponent<SpriteRenderer>().sprite;
                    position -= (sprite.rect.size / 2f - sprite.pivot) / sprite.pixelsPerUnit;
                }
                wanted.Add(new WantedProp { Prefab = prefab, Position = position, Mirrored = p.Mirrored, Layer = p.Layer });
            }

            // Iguais ao texto, os adereços ficam: recriá-los trocaria os ids do prefab e sujaria o diff a cada rodada.
            var old = room.Find("Props");
            if (old != null && SameProps(old, wanted))
                return;
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            var container = new GameObject("Props").transform;
            container.SetParent(room, false);
            foreach (var w in wanted)
            {
                var prop = (GameObject)PrefabUtility.InstantiatePrefab(w.Prefab, container);
                prop.transform.localPosition = w.Position;
                // Escala -1, e não flipX: vira o colisor junto com o desenho.
                if (w.Mirrored)
                    prop.transform.localScale = new Vector3(-1f, 1f, 1f);
                if (w.Layer == PropLayer.Standing)
                    continue;
                // A marca no chão e o que vai por cima de outro adereço não têm colisor (aprovado no MU-02): no
                // chão, travariam o andar onde não há nada de pé; por cima, o adereço de baixo já bloqueia. A
                // passagem também não: anda-se por cima dela. Nem o 'sobre': quem bloqueia é a água ou a parede.
                foreach (var collider in prop.GetComponents<Collider2D>())
                    collider.enabled = false;
                prop.GetComponent<SpriteRenderer>().sortingOrder = OrderOf(w.Layer);
            }
        }

        // A ordem de quem não fica de pé; o adereço de pé guarda a do próprio prefab.
        static int OrderOf(PropLayer layer) => layer == PropLayer.Ground ? GroundMarkOrder
            : layer == PropLayer.Crossing ? CrossingOrder
            : layer == PropLayer.Overlay ? OverlayOrder : OverOrder;

        static bool SameProps(Transform container, List<WantedProp> wanted)
        {
            if (container.childCount != wanted.Count)
                return false;
            for (int i = 0; i < wanted.Count; i++)
            {
                var child = container.GetChild(i);
                var w = wanted[i];
                if (PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject) != w.Prefab)
                    return false;
                if ((Vector2)child.localPosition != w.Position || child.localScale.x != (w.Mirrored ? -1f : 1f))
                    return false;
                bool solid = w.Layer == PropLayer.Standing;
                if (child.GetComponents<Collider2D>().Any(c => c.enabled != solid))
                    return false;
                // Sem esta conferência, trocar só a palavra (de 'chão' para 'sobre', no SA-09) deixaria a ordem antiga.
                if (!solid && child.GetComponent<SpriteRenderer>().sortingOrder != OrderOf(w.Layer))
                    return false;
            }
            return true;
        }

        // O colisor segue a beirada desenhada (MU-09): o tile inteiro travava o chão das peças de borda, quase um tile
        // inteiro na borda de baixo das salas. O colisor dos tiles se desliga, e as partes de cada tile viram caixas,
        // juntadas pela linha e unidas pelo CompositeCollider2D do tilemap; regravadas só se mudarem, como a Border.
        static void SolidParts(Tilemap map, System.Func<int, int, bool> takes, System.Func<int, int, List<(float X, float Y, float W, float H)>> partsOf)
        {
            map.GetComponent<TilemapCollider2D>().enabled = false;
            var parts = new List<Rect>();
            for (int row = 0; row < RoomLayout.Height; row++)
                for (int column = 0; column < RoomLayout.Width; column++)
                    if (takes(column, row))
                        foreach (var p in partsOf(column, row))
                            parts.Add(new Rect(column - RoomLayout.Width / 2 + p.X, RoomLayout.Height / 2 - row + p.Y, p.W, p.H));

            var wanted = new List<Rect>();
            foreach (var part in parts.OrderBy(p => p.y).ThenBy(p => p.height).ThenBy(p => p.x))
            {
                int last = wanted.Count - 1;
                if (last >= 0 && wanted[last].y == part.y && wanted[last].height == part.height && wanted[last].xMax == part.x)
                    wanted[last] = new Rect(wanted[last].x, part.y, wanted[last].width + part.width, part.height);
                else
                    wanted.Add(part);
            }

            var current = map.GetComponents<BoxCollider2D>();
            bool same = current.Length == wanted.Count
                && current.Zip(wanted, (c, w) => c.offset == w.center && c.size == w.size).All(s => s);
            if (!same)
            {
                foreach (var box in current)
                    Object.DestroyImmediate(box);
                foreach (var w in wanted)
                {
                    var box = map.gameObject.AddComponent<BoxCollider2D>();
                    box.offset = w.center;
                    box.size = w.size;
                    box.compositeOperation = Collider2D.CompositeOperation.Merge;
                }
            }
            // Sem nenhuma parte, o composite guardava a forma antiga dos tiles e ainda travava (a Arena, sem penhasco), e
            // ele não aceita ser desligado: sai quando não há o que juntar, e volta, refeito, quando há.
            var composite = map.GetComponent<CompositeCollider2D>();
            if (wanted.Count == 0)
            {
                if (composite != null)
                    Object.DestroyImmediate(composite);
                return;
            }
            if (composite == null)
                composite = map.gameObject.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            composite.GenerateGeometry();
        }

        // A parede invisível na borda (aprovada no MU-02): todo tile de chão da borda fora da porta ganha, do lado de
        // fora, uma faixa na layer Wall. Sem ela, o ninja sairia pela abertura que a porta não cobre e pelos recuos
        // abertos até a borda (o altar do Fujin, o santuário do Raijin). Fora do tile, a faixa não tira chão da sala.
        const float BorderThickness = 0.25f;

        static void BuildBorder(Transform room, RoomLayout layout)
        {
            var wanted = new List<Rect>();
            for (int row = 0; row < RoomLayout.Height; row++)
            {
                for (int column = 0; column < RoomLayout.Width; column++)
                {
                    // A porta bloqueia no RoomLayout (fica fechada enquanto há inimigo); o chão de verdade, não.
                    if (layout.Blocks(column, row))
                        continue;
                    var center = CellCenter(column, row);
                    if (row == 0)
                        wanted.Add(new Rect(center.x - 0.5f, center.y + 0.5f, 1f, BorderThickness));
                    if (row == RoomLayout.Height - 1)
                        wanted.Add(new Rect(center.x - 0.5f, center.y - 0.5f - BorderThickness, 1f, BorderThickness));
                    if (column == 0)
                        wanted.Add(new Rect(center.x - 0.5f - BorderThickness, center.y - 0.5f, BorderThickness, 1f));
                    if (column == RoomLayout.Width - 1)
                        wanted.Add(new Rect(center.x + 0.5f, center.y - 0.5f, BorderThickness, 1f));
                }
            }

            var border = room.Find("Border");
            if (wanted.Count == 0)
            {
                if (border != null)
                    Object.DestroyImmediate(border.gameObject);
                return;
            }
            var current = border != null ? border.GetComponents<BoxCollider2D>() : new BoxCollider2D[0];
            bool same = current.Length == wanted.Count
                && current.Zip(wanted, (c, w) => c.offset == w.center && c.size == w.size).All(s => s);
            if (same)
                return;
            if (border != null)
                Object.DestroyImmediate(border.gameObject);
            var go = new GameObject("Border") { layer = LayerMask.NameToLayer("Wall") };
            go.transform.SetParent(room, false);
            foreach (var w in wanted)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.offset = w.center;
                box.size = w.size;
            }
        }

        // Põe as salas do mundo da cena aberta lado a lado (design, seção 3), com as portas alinhadas pelo
        // WorldLayout, e grava no GameFlow a lista da cena na ordem do asset do mundo, que é o dono dela.
        // A primeira sala fica onde está; as outras se encaixam a partir dela.
        static void PlaceWorld()
        {
            var flow = Object.FindAnyObjectByType<GameFlow>(FindObjectsInactive.Include);
            if (flow == null)
                return;
            var flowSo = new SerializedObject(flow);
            var world = flowSo.FindProperty("world").objectReferenceValue as WorldDefinition;
            var parent = GameObject.Find("Rooms");
            if (world == null || parent == null)
            {
                Debug.LogError("Enma: a cena aberta não tem GameFlow com mundo ou o objeto Rooms; as salas não foram encaixadas.");
                return;
            }

            var layouts = new List<RoomLayout>();
            foreach (var prefab in world.Rooms)
                layouts.Add(RoomLayout.Parse(File.ReadAllText($"{RoomsFolder}/{prefab.name}.txt")));
            TilePoint[] places;
            try
            {
                places = WorldLayout.Place(layouts);
            }
            catch (System.FormatException error)
            {
                Debug.LogError($"Enma: o mundo {world.name} não se encaixa: {error.Message}");
                return;
            }

            var instances = new List<RoomController>();
            Vector3 firstPosition = Vector3.zero;
            for (int i = 0; i < world.Rooms.Count; i++)
            {
                var prefab = world.Rooms[i];
                var existing = parent.transform.Find(prefab.name);
                GameObject instance;
                if (existing != null)
                    instance = existing.gameObject;
                else
                {
                    instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent.transform);
                    instance.name = prefab.name;
                }
                if (i == 0)
                    firstPosition = instance.transform.position;
                else
                    instance.transform.position = firstPosition + new Vector3(places[i].X - places[0].X, places[i].Y - places[0].Y, 0f);
                instances.Add(instance.GetComponent<RoomController>());
            }

            var list = flowSo.FindProperty("rooms");
            list.arraySize = instances.Count;
            for (int i = 0; i < instances.Count; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = instances[i];
            flowSo.ApplyModifiedPropertiesWithoutUndo();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);
            Debug.Log($"Enma: mundo {world.name} encaixado com {instances.Count} salas");
        }

        // A porta trancável fica na saída; a de trás, na entrada, fica sempre fechada: só se anda para a frente.
        static GameObject DoorAt(Transform room, string name, Door? door)
        {
            var existing = room.Find(name);
            if (!door.HasValue)
            {
                if (existing != null)
                    Object.DestroyImmediate(existing.gameObject);
                return null;
            }

            GameObject go;
            if (existing != null)
                go = existing.gameObject;
            else
            {
                go = new GameObject(name);
                go.transform.SetParent(room, false);
                go.layer = LayerMask.NameToLayer("Wall");
                go.AddComponent<SpriteRenderer>();
                go.AddComponent<BoxCollider2D>();
            }

            // A porta é a corda do selo (MU-08), um desenho só em modo Tiled, centrado na fileira: o colisor cobre os
            // tiles da porta, e a corda passa meio tile para cada lado, por cima da beirada da abertura.
            var shape = LockedDoorShape.For(door.Value);
            go.transform.localPosition = CellCenter(door.Value.Column, door.Value.Row) + new Vector2(shape.CenterX, shape.CenterY);
            var box = go.GetComponent<BoxCollider2D>();
            var size = shape.Vertical ? new Vector2(1f, door.Value.Length) : new Vector2(door.Value.Length, 1f);
            if (box.size != size)
                box.size = size;
            if (box.offset != Vector2.zero)
                box.offset = Vector2.zero;

            var rope = go.GetComponent<SpriteRenderer>();
            var sprite = Load<Sprite>(SharedArt + (shape.Vertical ? "locked_door_v.png" : "locked_door_h.png"));
            var drawSize = new Vector2(shape.Width, shape.Height);
            if (rope.sprite != sprite)
                rope.sprite = sprite;
            if (rope.drawMode != SpriteDrawMode.Tiled)
                rope.drawMode = SpriteDrawMode.Tiled;
            if (rope.tileMode != SpriteTileMode.Continuous)
                rope.tileMode = SpriteTileMode.Continuous;
            if (rope.size != drawSize)
                rope.size = drawSize;
            if (rope.flipX != shape.Mirrored)
                rope.flipX = shape.Mirrored;
            // Acima das paredes (−5), para a corda cobrir a beirada; abaixo dos personagens.
            if (rope.sortingOrder != -4)
                rope.sortingOrder = -4;

            // Os pedaços de um tile da parede antiga saem: a corda já cobre a fileira inteira.
            for (int i = go.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(go.transform.GetChild(i).gameObject);
            return go;
        }

        const string SharedArt = "Assets/_Project/Art/Shared/";

        // A direção da fileira da porta, em coordenadas da sala: para a direita em cima e embaixo, para baixo nas
        // laterais (a linha do texto cresce para baixo).
        static Vector2 Along(Door door) =>
            door.Side == DoorSide.Top || door.Side == DoorSide.Bottom ? Vector2.right : Vector2.down;

        // O gatilho de saída fica na raiz: o OnTriggerEnter2D só chega ao RoomController por colliders do próprio objeto.
        static Collider2D ExitTrigger(GameObject room, Door? exit)
        {
            var trigger = room.GetComponent<BoxCollider2D>();
            if (!exit.HasValue)
            {
                if (trigger != null)
                    Object.DestroyImmediate(trigger);
                return null;
            }
            if (trigger == null)
                trigger = room.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            var step = Along(exit.Value);
            int extra = exit.Value.Length - 1;
            var size = new Vector2(Mathf.Abs(step.x) * extra + 1f, Mathf.Abs(step.y) * extra + 1f);
            var offset = CellCenter(exit.Value.Column, exit.Value.Row) + step * extra / 2f;
            if (trigger.size != size)
                trigger.size = size;
            if (trigger.offset != offset)
                trigger.offset = offset;
            return trigger;
        }

        // O ninja aparece no primeiro tile depois da porta de entrada.
        static Transform EntryPoint(Transform room, Door? entrance)
        {
            var point = room.Find("EntryPoint");
            if (point == null)
            {
                point = new GameObject("EntryPoint").transform;
                point.SetParent(room, false);
            }
            if (entrance.HasValue)
            {
                var e = entrance.Value;
                int column = e.Column + (e.Side == DoorSide.Left ? 1 : e.Side == DoorSide.Right ? -1 : 0);
                int row = e.Row + (e.Side == DoorSide.Top ? 1 : e.Side == DoorSide.Bottom ? -1 : 0);
                // No meio da fileira: o ninja entra pelo centro da abertura.
                Vector3 position = CellCenter(column, row) + Along(e) * (e.Length - 1) / 2f;
                if (point.localPosition != position)
                    point.localPosition = position;
            }
            return point;
        }

        // Um inimigo dentro da parede ou da água nunca alcança o ninja e trava a sala fechada.
        static void CheckStandingOnFloor(string name, Transform room, RoomLayout layout)
        {
            var standing = new List<Transform>();
            foreach (var enemy in room.GetComponentsInChildren<EnemyBrain>(true))
                standing.Add(enemy.transform);
            foreach (var oni in room.GetComponentsInChildren<OniBrain>(true))
                standing.Add(oni.transform);
            var entry = room.Find("EntryPoint");
            if (entry != null)
                standing.Add(entry);

            // Pelo Blocks do tile, e não pelo caractere: com a grade dos cantos, o penhasco e a água estão em tiles de
            // '.'. E pelos colisores dos adereços, que bloqueiam o caminho do mesmo jeito (RoomController.Path).
            var props = RoomController.PropTiles(room);
            var crossing = RoomController.CrossingTiles(room);
            foreach (var t in standing)
            {
                Vector2 local = room.InverseTransformPoint(t.position);
                int column = Mathf.FloorToInt(local.x) + RoomLayout.Width / 2;
                int row = RoomLayout.Height / 2 - Mathf.RoundToInt(local.y);
                bool inside = column >= 0 && row >= 0 && column < RoomLayout.Width && row < RoomLayout.Height;
                if (!inside || (layout.Blocks(column, row) && !crossing[column, row]) || props[column, row])
                    Debug.LogError($"Enma: em {name}, {t.name} em {local} não está em cima de chão (coluna {column}, linha {row})");
            }
        }

        static Transform Child(Transform parent, string name, Vector3 localPosition)
        {
            var child = parent.Find(name);
            if (child == null)
            {
                child = new GameObject(name).transform;
                child.SetParent(parent, false);
                child.localPosition = localPosition;
            }
            return child;
        }

        // Paredes e água bloqueiam como as salas da Tarefa 17: layer Wall, colisor do tilemap juntado num composto.
        static Tilemap TilemapIn(Transform grid, string name, string layer, int order, bool solid)
        {
            var go = Child(grid, name, Vector3.zero).gameObject;
            go.layer = LayerMask.NameToLayer(layer);
            // Sem "??": um componente ausente pode voltar como objeto falso-nulo do Unity, que o "??" não reconhece.
            var tilemap = go.GetComponent<Tilemap>();
            if (tilemap == null)
                tilemap = go.AddComponent<Tilemap>();
            var renderer = go.GetComponent<TilemapRenderer>();
            if (renderer == null)
                renderer = go.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = order;
            if (solid && go.GetComponent<TilemapCollider2D>() == null)
            {
                var body = go.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Static;
                go.AddComponent<TilemapCollider2D>().compositeOperation = Collider2D.CompositeOperation.Merge;
                go.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;
            }
            return tilemap;
        }

        static T Load<T>(string path, bool spriteFromTile = false) where T : Object
        {
            if (spriteFromTile && typeof(T) == typeof(Sprite))
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile != null)
                    return tile.sprite as T;
            }
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                throw new System.IO.FileNotFoundException($"Enma: asset não encontrado: {path}");
            return asset;
        }
    }
}
