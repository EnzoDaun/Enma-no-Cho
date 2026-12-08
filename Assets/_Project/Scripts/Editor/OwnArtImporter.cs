using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Game.EditorTools
{
    // Importa a arte própria copiada de arte-propria (design, seção 7, item 7): são centenas de PNGs, e acertar
    // cada um à mão erraria algum pivô. Só grava o que mudou, para rodar de novo não sujar o git diff, e não
    // apaga nada: o que sair da pasta de origem sai à mão, num commit visível.
    static class OwnArtImporter
    {
        const string MenuPath = "Enma/Arte própria/Importar";
        const string ArtRoot = "Assets/_Project/Art";
        const int PixelsPerUnit = 16;

        // O andar fecha o ciclo em 0,5 s, como na demo (8 quadros a 16/s), para o passo casar com a velocidade
        // de andar; a pose única dura 1 s, também como na demo.
        const float WalkFrameRate = 16f;
        const float SingleFrameRate = 1f;

        // As variações do Mundo 2 (LEIA.txt de Enemies) usam a máquina do original e trocam só os clipes.
        static readonly Dictionary<string, string> VariantOf = new Dictionary<string, string>
        {
            { "TenguDark", "Tengu" },
            { "LanternGreen", "Lantern" },
            { "KappaRed", "Kappa" },
        };

        // Arquivos que não são quadro de animação: o retrato vai para a UI, que ignora o pivô.
        static readonly HashSet<string> Stills = new HashSet<string> { "portrait" };

        static readonly string[] LoopActions = { "idle", "walk" };

        // Os clipes dos chefes (LEIA.txt de Bosses): o Oni a 100 ms por quadro; o Fujin e o Raijin entre 100 e
        // 130 ms, mais lentos no que respira (parado, morte, rugido) e mais rápidos no que bate. O golpe com o
        // aviso no meio é dividido em preparação, que para no quadro do aviso, e soltura: assim o aviso é o fim
        // de um clipe, e o código do chefe não precisa saber em que fração do clipe ele cai.
        static readonly BossClip[] BossClips =
        {
            new BossClip("Oni", "idle", 0.10f, true),
            new BossClip("Oni", "walk", 0.10f, true),
            // sweep_00 é o aviso: o código segura o primeiro quadro, como no Oni da demo.
            new BossClip("Oni", "sweep", 0.10f, false),
            new BossClip("Oni", "club_raise", 0.10f, false),
            new BossClip("Oni", "hurt", 0.10f, false),
            new BossClip("Oni", "death", 0.10f, false),

            new BossClip("Fujin", "idle", 0.13f, true),
            new BossClip("Fujin", "float", 0.12f, true),
            new BossClip("Fujin", "gust_windup", 0.12f, false, "gust", 0, 1, 2, 3),
            // Depois do gust_08, a volta pelos quadros 02, 01 e 00: indo direto para o parado, o saco pulava.
            new BossClip("Fujin", "gust_release", 0.10f, false, "gust", 4, 5, 6, 7, 8, 2, 1, 0),
            new BossClip("Fujin", "whirlwind_cast", 0.11f, false),
            new BossClip("Fujin", "blade_cast", 0.10f, false),
            new BossClip("Fujin", "hurt", 0.10f, false),
            new BossClip("Fujin", "death", 0.13f, false),

            new BossClip("Raijin", "idle", 0.13f, true),
            new BossClip("Raijin", "float", 0.12f, true),
            new BossClip("Raijin", "drums", 0.10f, false),
            new BossClip("Raijin", "slam_windup", 0.12f, false, "slam", 0, 1, 2, 3),
            new BossClip("Raijin", "slam_release", 0.10f, false, "slam", 4, 5, 6, 7, 8),
            new BossClip("Raijin", "point", 0.11f, false),
            // 9 quadros a 130 ms dão 1,17 s, perto da parada de 1,2 s da troca de fase (design, seção 6).
            new BossClip("Raijin", "roar", 0.13f, false),
            new BossClip("Raijin", "hurt", 0.10f, false),
            new BossClip("Raijin", "death", 0.13f, false),

            // O Enma de 130 a 140 ms (LEIA.txt de Bosses): o parado respira devagar, e o gesto do shaku é mais vivo.
            new BossClip("Enma", "idle", 0.14f, true),
            new BossClip("Enma", "talk", 0.13f, true),
            // A abertura (NI-05): a folha não tem quadro de olhos fechados; o piscar do parado tem, do 01 ao 03. O 03
            // é o último fechado, e o 04 e o 05 levam o corpo de volta ao idle_00: o idle começa dali sem pulo.
            new BossClip("Enma", "eyes_closed", 0.14f, true, "idle", 3),
            new BossClip("Enma", "eyes_open", 0.14f, false, "idle", 3, 4, 5),
        };

        // As folhas dos objetos (LEIA.txt de Bosses): o mesmo corte do Flam do Ninja Adventure.
        static readonly Dictionary<string, Vector2Int> SheetCells = new Dictionary<string, Vector2Int>
        {
            { "wind_blade_slash_sheet", new Vector2Int(32, 32) },
            { "thunder_ring_sheet", new Vector2Int(25, 30) },
        };

        // O raio encontra o centro do círculo em (16, 88), contado do alto da tela de 32x96.
        static readonly Vector2 LightningPivot = new Vector2(16f / 32f, 1f - 88f / 96f);

        class BossClip
        {
            public readonly string Character, Clip, Source;
            public readonly float FrameTime;
            public readonly bool Loop;
            public readonly int[] Frames;

            public BossClip(string character, string clip, float frameTime, bool loop, string source = null, params int[] frames)
            {
                Character = character;
                Clip = clip;
                FrameTime = frameTime;
                Loop = loop;
                Source = source ?? clip;
                Frames = frames.Length > 0 ? frames : null;
            }
        }

        [MenuItem(MenuPath)]
        static void Import()
        {
            // Gravar assets no Play Mode mistura o que o jogo mudou em memória com o que vai para o repositório.
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Importar a arte própria recusa o Play Mode: saia do Play e rode de novo.");
                return;
            }

            var report = new Report();
            foreach (var folder in CharacterFolders())
                ImportCharacter(folder, report);
            foreach (var pair in VariantOf)
                BuildOverride(pair.Key, pair.Value, report);
            foreach (var folder in BossFolders())
                ImportBoss(folder, report);
            if (AssetDatabase.IsValidFolder(ArtRoot + "/Bosses/Objects"))
                ImportObjects(ArtRoot + "/Bosses/Objects", report);
            foreach (var folder in PropFolders())
                ImportProps(folder, report);
            ImportSafeRoom(report);
            ImportShared(report);
            ImportItems(report);
            AssetDatabase.SaveAssets();
            Debug.Log($"Arte própria: {report.Textures} imagens reimportadas, {report.Clips} clipes, {report.Controllers} controladores e {report.Prefabs} adereços gravados.");
        }

        [MenuItem(MenuPath, true)]
        static bool CanImport() => !EditorApplication.isPlayingOrWillChangePlaymode;

        class Report
        {
            public int Textures, Clips, Controllers, Prefabs;
        }

        // Os adereços dos mundos (design, seção 7, "Cenários"): um prefab por arte, em Prefabs/Props com o caminho
        // da arte (Art/World1/Animated/willow_00..07 -> Prefabs/Props/World1/Animated/willow), que a lista da sala
        // cita pelo mesmo caminho (design, seção 8).
        const string PropPrefabRoot = "Assets/_Project/Prefabs/Props";
        // Ending é a arte do final (SF-03): a família em silhueta, posta na margem do Sanzu como um adereço.
        static readonly string[] PropFolderNames = { "Props", "Animated", "FujinArena", "RaijinArena", OverlayFolder, "Ending" };
        // As pedras molhadas e o ancinho (MU-06): um desenho da sala inteira, posto com 'sobre', que o montador deixa
        // sem colisor. Sem caixas no prefab: as do pé seriam dezenas de trechos da margem, todas desligadas.
        const string OverlayFolder = "Overlays";

        // O colisor olha as 4 linhas de baixo do desenho e tem meio tile de altura, como o pilar da demo: segura o
        // ninja pelos pés, que é o colisor dele que bate em parede (design, seção 7, item 5).
        const int FootRows = 4;
        const float ColliderHeight = 0.5f;

        // Os adereços animados tocam em laço (LEIA.txt de World1 e World3): a chama mais rápida que o vento no
        // salgueiro, na bandeira e na fita. A lanterna azul é a mesma chama da lanterna; os cata-ventos giram no
        // vento mais rápido que o pano (0,8 s por volta); o vapor da fumarola sobe devagar, como o pano.
        static readonly Dictionary<string, float> PropFrameTimes = new Dictionary<string, float>
        {
            { "lantern", 0.10f },
            { "willow", 0.125f },
            { "banner", 0.125f },
            { "ribbon", 0.125f },
            { "blue_lantern", 0.10f },
            { "pinwheels", 0.10f },
            { "fumarole", 0.125f },
        };

        // A arte que divide a tela com outra e vai no mesmo lugar usa o pivô da outra (LEIA.txt de World1 e World2):
        // pelo desenho próprio, o selo ficaria 13 px acima do vão do torii.
        static readonly Dictionary<string, string> SharedCanvas = new Dictionary<string, string> { { "torii_seal", "torii" } };

        // A luz é a da lanterna da demo, com a cor e o lugar de cada arte; a chave é o caminho da arte, e senão o nome.
        // A lanterna de pedra dos mundos tem chama clara, e não laranja, que é a cor dos avisos (design, seção 7). No
        // santuário não há aviso: a lanterna, a forja e as velas do altar ficam com a chama quente da demo, no ponto
        // medido no desenho (o centro dos pixels da chama, em unidades a partir do pé). Pelo nome só, a lanterna do
        // santuário ganharia a chama clara dos mundos.
        static readonly Dictionary<string, PropLight> PropLights = new Dictionary<string, PropLight>
        {
            { "lantern", new PropLight(new Color(1f, 0.95f, 0.85f), null) },
            // A chama azul do Mundo 3 (MU-05): a cor média da chama (0,44; 0,71; 0,93), com o azul em 1, e o centro dela,
            // igual nos 6 quadros; com o lugar da lanterna da demo, a luz sairia 0,1 un abaixo da chama.
            { "blue_lantern", new PropLight(new Color(0.47f, 0.76f, 1f), new Vector2(-0.06f, 1.51f)) },
            { "SafeRoom/Props/lantern", new PropLight(null, new Vector2(0f, 1.69f)) },
            { "SafeRoom/Props/workshop", new PropLight(null, new Vector2(-0.66f, 1.35f)) },
            { "SafeRoom/Props/jizo_shrine", new PropLight(null, new Vector2(0f, 1.49f)) },
        };

        // Nulo, em cada campo: o da luz da lanterna da demo, que é a dona da chama quente.
        struct PropLight
        {
            public Color? Color;
            public Vector2? Position;

            public PropLight(Color? color, Vector2? position)
            {
                Color = color;
                Position = position;
            }
        }

        // As partículas que saem de um adereço (MU-06): as brasas da lanterna de pedra e o vapor da fumarola. Filho
        // do prefab, como a luz, para irem junto a toda sala que cita a arte; sem elas na tabela, cada sala teria de
        // pôr o sistema à mão em cima de cada lanterna.
        static readonly Dictionary<string, PropParticle> PropParticles = new Dictionary<string, PropParticle>
        {
            { "World1/Animated/lantern", new PropParticle("Embers", new Vector2(0f, 1.5f)) },
            { "World3/Animated/fumarole", new PropParticle("Steam", new Vector2(0f, 0.8f)) },
        };

        const string ParticleRoot = "Assets/_Project/Prefabs/Particles";

        struct PropParticle
        {
            public string Prefab;
            public Vector2 Position;

            public PropParticle(string prefab, Vector2 position)
            {
                Prefab = $"{ParticleRoot}/{prefab}.prefab";
                Position = position;
            }
        }

        const string DemoLantern = "Assets/_Project/Prefabs/Props/Lantern.prefab";
        // O material dos adereços da demo, que a luz 2D ilumina.
        const string DemoPillar = "Assets/_Project/Prefabs/Props/Pillar.prefab";

        static IEnumerable<string> CharacterFolders()
        {
            if (AssetDatabase.IsValidFolder(ArtRoot + "/Ninja"))
                yield return ArtRoot + "/Ninja";
            if (AssetDatabase.IsValidFolder(ArtRoot + "/Enemies"))
                foreach (var sub in AssetDatabase.GetSubFolders(ArtRoot + "/Enemies").OrderBy(s => s))
                    yield return sub;
        }

        static IEnumerable<string> BossFolders()
        {
            if (!AssetDatabase.IsValidFolder(ArtRoot + "/Bosses"))
                yield break;
            foreach (var sub in AssetDatabase.GetSubFolders(ArtRoot + "/Bosses").OrderBy(s => s))
                if (Path.GetFileName(sub) != "Objects")
                    yield return sub;
        }

        static List<string> Pngs(string folder) =>
            Directory.GetFiles(folder, "*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p).ToList();

        static void ImportCharacter(string folder, Report report)
        {
            string character = Path.GetFileName(folder);
            var groups = Pngs(folder).GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p))).ToList();

            foreach (var group in groups)
            {
                if (Stills.Contains(group.Key))
                {
                    foreach (var path in group)
                        ApplyImport(path, new Vector2(0.5f, 0.5f), report);
                    continue;
                }

                // Os pés de uma animação ficam numa linha só: medidos quadro a quadro, o balanço do andar sumiria.
                // A linha mais baixa da animação serve aqui porque a tela maior é a do parado com a mesma folga
                // dos dois lados, e nenhuma animação desce abaixo dos pés.
                var frames = group.ToList();
                int? bottom = LowestRow(frames, out int height);
                if (bottom == null)
                    return;

                // No x, o centro da tela: as telas maiores são a do parado com a mesma folga dos dois lados.
                var pivot = new Vector2(0.5f, (float)bottom.Value / height);
                foreach (var path in frames)
                    ApplyImport(path, pivot, report);

                var sprites = frames.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).ToArray();
                bool loop = LoopActions.Contains(group.Key.Split('_')[0]);
                WriteClip(folder, character, group.Key, sprites, sprites.Length > 1 ? WalkFrameRate : SingleFrameRate, loop, report);
            }

            if (!VariantOf.ContainsKey(character))
                BuildController(folder, character, groups.Select(g => g.Key).Where(k => !Stills.Contains(k)), "idle_down", report);
        }

        // As telas dos chefes são alinhadas por baixo (a rajada de 96x80 tem os pés na mesma linha do parado de
        // 72x72), e algumas animações descem abaixo dos pés de propósito, como a nuvem do Raijin no flutuar. Por
        // isso os pés de todas as animações são os do parado; com a linha mais baixa de cada animação, a nuvem
        // pularia 4 px na troca do parado para o flutuar.
        static void ImportBoss(string folder, Report report)
        {
            string character = Path.GetFileName(folder);
            var groups = Pngs(folder).GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p)))
                .ToDictionary(g => g.Key, g => g.ToList());
            // O retrato do Enma vai para a UI, como o do ninja: sem clipe e com o pivô no centro. Na tabela dos clipes,
            // ele seria uma animação sem linha, e o importador pararia com erro.
            foreach (var still in groups.Keys.Where(Stills.Contains).ToList())
            {
                foreach (var path in groups[still])
                    ApplyImport(path, new Vector2(0.5f, 0.5f), report);
                groups.Remove(still);
            }

            if (!groups.TryGetValue("idle", out var idle))
            {
                Debug.LogError($"{folder}: chefe sem o parado; os pés de todas as animações saem dele.");
                return;
            }
            int? feet = LowestRow(idle, out _);
            if (feet == null)
                return;

            foreach (var group in groups)
            {
                int height = TextureHeight(group.Value[0]);
                var pivot = new Vector2(0.5f, (float)feet.Value / height);
                foreach (var path in group.Value)
                    ApplyImport(path, pivot, report);
            }

            var clips = BossClips.Where(c => c.Character == character).ToList();
            foreach (var missing in groups.Keys.Where(k => clips.All(c => c.Source != k)))
                Debug.LogError($"{folder}: a animação {missing} não tem linha na tabela de clipes; sem ela o tempo por quadro seria chutado.");

            foreach (var spec in clips)
            {
                if (!groups.TryGetValue(spec.Source, out var frames))
                {
                    Debug.LogError($"{folder}: a tabela pede {spec.Source}, que não está na pasta.");
                    continue;
                }
                var order = spec.Frames ?? Enumerable.Range(0, frames.Count).ToArray();
                var sprites = order.Select(i => AssetDatabase.LoadAssetAtPath<Sprite>(frames[i])).ToArray();
                WriteClip(folder, character, spec.Clip, sprites, 1f / spec.FrameTime, spec.Loop, report);
            }

            BuildController(folder, character, clips.Select(c => c.Clip), "idle", report);
        }

        // Os objetos dos golpes não ganham clipe: o código toca os quadros pelo FxSprite e pelo Projectile, que já
        // desenham sem luz 2D (Sprite-Unlit-Default).
        static void ImportObjects(string folder, Report report)
        {
            foreach (var group in Pngs(folder).GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p))))
            {
                if (SheetCells.TryGetValue(group.Key, out var cell))
                {
                    foreach (var path in group)
                        ApplySheet(path, cell, report);
                }
                else if (group.Key == "lightning")
                {
                    foreach (var path in group)
                        ApplyImport(path, LightningPivot, report);
                }
                else if (group.Key == "whirlwind")
                {
                    // Anda pelo chão e é ordenado pelo eixo Y como os personagens: o pivô vai na base.
                    var frames = group.ToList();
                    int? bottom = LowestRow(frames, out int height);
                    if (bottom == null)
                        continue;
                    foreach (var path in frames)
                        ApplyImport(path, new Vector2(0.5f, (float)bottom.Value / height), report);
                }
                else
                {
                    // O projétil gira e voa pelo meio: o pivô vai no centro.
                    foreach (var path in group)
                        ApplyImport(path, new Vector2(0.5f, 0.5f), report);
                }
            }
        }

        static IEnumerable<string> PropFolders()
        {
            foreach (var world in AssetDatabase.GetSubFolders(ArtRoot).Where(f => Path.GetFileName(f).StartsWith("World")).OrderBy(f => f))
                foreach (var name in PropFolderNames)
                    if (AssetDatabase.IsValidFolder($"{world}/{name}"))
                        yield return $"{world}/{name}";
            // Os adereços do santuário (SA-01) seguem a regra dos mundos: a lista da sala cita SafeRoom/Props/<arte>.
            if (AssetDatabase.IsValidFolder(SafeRoomArt + "/Props"))
                yield return SafeRoomArt + "/Props";
            if (AssetDatabase.IsValidFolder(SafeRoomArt + "/" + OverlayFolder))
                yield return SafeRoomArt + "/" + OverlayFolder;
        }

        const string SafeRoomArt = ArtRoot + "/SafeRoom";
        const string SharedArt = ArtRoot + "/Shared";
        // Os itens de arte própria (LEIA.txt de Items): a arma e o equipável no chão, a arma na mão e o ícone do HUD.
        const string ItemsArt = ArtRoot + "/Items";
        // As pontas da corda da porta trancada (LEIA.txt de Shared): 8 px em cada ponta do eixo comprido.
        const int DoorRopeEnd = 8;

        // A porta trancada (MU-08): pivô no centro e a borda nas pontas, para o modo Tiled repetir só o meio de 16 px.
        // Sem a borda, o Tiled repetiria a corda inteira, com as pontas no meio da porta.
        static void ImportShared(Report report)
        {
            if (!AssetDatabase.IsValidFolder(SharedArt))
                return;
            foreach (var path in Pngs(SharedArt).Where(p => Path.GetFileName(p).StartsWith("locked_door_")))
            {
                var border = TextureWidth(path) >= TextureHeight(path)
                    ? new Vector4(DoorRopeEnd, 0f, DoorRopeEnd, 0f)
                    : new Vector4(0f, DoorRopeEnd, 0f, DoorRopeEnd);
                ApplyImport(path, new Vector2(0.5f, 0.5f), border, report);
            }
            // As manchas do chão (MU-06): adereço como os dos mundos, citado na lista como Shared/ground_spot_<tamanho>
            // com a palavra 'chão'. Sem caixas: a marca no chão não segura ninguém, e o montador desliga o colisor.
            foreach (var path in Pngs(SharedArt).Where(p => Path.GetFileName(p).StartsWith("ground_spot_")))
            {
                int? feet = LowestRow(new List<string> { path }, out int height);
                if (feet == null)
                    continue;
                ApplyImport(path, new Vector2(0.5f, (float)feet.Value / height), report);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                string prefabPath = $"{PropPrefabRoot}/Shared/{Path.GetFileNameWithoutExtension(path)}.prefab";
                if (WritePropPrefab(prefabPath, sprite, null, new List<Rect>(), null))
                    report.Prefabs++;
            }
        }

        // Os itens seguem as armas do conjunto, e não o pivô nos pés dos personagens: no chão e no HUD o pivô vai no
        // centro, porque o baú e a troca põem o item no meio da célula; na mão (_hand), na borda de cima, no meio dos
        // pixels da linha de cima, que é o cabo com a lâmina para baixo, para a arma girar em volta da mão como a
        // KatanaInHand. No meio da borda, a foice da kusarigama, com o cabo no canto, giraria em volta do vazio.
        static void ImportItems(Report report)
        {
            if (!AssetDatabase.IsValidFolder(ItemsArt))
                return;
            foreach (var path in Pngs(ItemsArt))
            {
                bool inHand = Path.GetFileNameWithoutExtension(path).EndsWith("_hand");
                ApplyImport(path, inHand ? new Vector2(TopRowCenter(path), 1f) : new Vector2(0.5f, 0.5f), report);
            }
        }

        // O idle dos NPCs (LEIA.txt de SafeRoom não dá o tempo): 150 ms por quadro, mais calmo que o parado dos chefes
        // (100 a 130 ms), porque eles só respiram na estação; o sapo tem 2 quadros, e a 150 ms piscaria.
        static readonly Dictionary<string, float> NpcFrameTimes = new Dictionary<string, float>
        {
            { "Blacksmith", 0.15f },
            { "Merchant", 0.15f },
            { "Master", 0.15f },
            { "Frog", 0.40f },
        };

        // O pátio do santuário (SA-01): os tilesets (Courtyard e Path) com o pivô no centro, como o terreno dos
        // mundos, e um prefab por NPC em Prefabs/Props/SafeRoom/Npcs, que a lista da sala cita como um adereço.
        static void ImportSafeRoom(Report report)
        {
            if (!AssetDatabase.IsValidFolder(SafeRoomArt))
                return;
            foreach (var sub in AssetDatabase.GetSubFolders(SafeRoomArt))
                if (File.Exists(sub + "/meta.json"))
                    foreach (var path in Pngs(sub))
                        ApplyImport(path, new Vector2(0.5f, 0.5f), report);
            if (AssetDatabase.IsValidFolder(SafeRoomArt + "/Npcs"))
                foreach (var sub in AssetDatabase.GetSubFolders(SafeRoomArt + "/Npcs").OrderBy(s => s))
                    ImportNpc(sub, report);
        }

        // O NPC fica parado na estação: o idle em laço; o boneco não tem idle, e o hit_00 serve de parado (LEIA.txt de
        // SafeRoom). O golpe do boneco é de outro card. Sólido pelo pé, como os adereços, para o ninja não atravessá-lo.
        static void ImportNpc(string folder, Report report)
        {
            string name = Path.GetFileName(folder);
            var groups = Pngs(folder).GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p)))
                .ToDictionary(g => g.Key, g => g.ToList());
            // O retrato da caixa de diálogo (SA-02) vai para a UI, como o do Enma: pivô no centro, fora do parado.
            foreach (var portrait in groups.Keys.Where(Stills.Contains).ToList())
            {
                foreach (var path in groups[portrait])
                    ApplyImport(path, new Vector2(0.5f, 0.5f), report);
                groups.Remove(portrait);
            }
            if (groups.Count == 0)
                return;
            var still = groups.TryGetValue("idle", out var idle) ? idle : groups.OrderBy(g => g.Key).First().Value;
            int? feet = LowestRow(new List<string> { still[0] }, out int height);
            if (feet == null)
                return;
            var pivot = new Vector2(0.5f, (float)feet.Value / height);
            foreach (var path in still)
                ApplyImport(path, pivot, report);
            var sprites = still.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).ToArray();

            RuntimeAnimatorController controller = null;
            if (idle != null && sprites.Length > 1)
            {
                if (!NpcFrameTimes.TryGetValue(name, out float frameTime))
                {
                    Debug.LogError($"{folder}: o NPC {name} não tem linha na tabela de tempos; sem ela o tempo por quadro seria chutado.");
                    return;
                }
                WriteClip(folder, name, "idle", sprites, 1f / frameTime, true, report);
                BuildController(folder, name, new[] { "idle" }, "idle", report);
                controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{folder}/{name}.controller");
            }

            string prefabPath = $"{PropPrefabRoot}/SafeRoom/Npcs/{name}.prefab";
            if (WritePropPrefab(prefabPath, sprites[0], controller, FootBoxes(still[0], feet.Value), null))
                report.Prefabs++;
        }

        static void ImportProps(string folder, Report report)
        {
            // A subpasta com meta.json é um tileset (as nuvens da Arena do Fujin): peças com o pivô no centro, como o
            // terreno, que o RoomBuilder escolhe pelos cantos.
            foreach (var sub in AssetDatabase.GetSubFolders(folder))
                if (File.Exists(sub + "/meta.json"))
                    foreach (var path in Pngs(sub))
                        ApplyImport(path, new Vector2(0.5f, 0.5f), report);

            var groups = Pngs(folder).GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p)))
                .ToDictionary(g => g.Key, g => g.ToList());
            foreach (var group in groups)
            {
                string name = group.Key;
                var frames = group.Value;
                // Medido nas cenas aprovadas (MU-02): x é o centro da tela, e y, a borda de baixo da linha mais
                // baixa do desenho do quadro 00, que é o parado e o que as cenas mostram.
                var pivotFrames = SharedCanvas.TryGetValue(name, out var owner) && groups.ContainsKey(owner) ? groups[owner] : frames;
                int? feet = LowestRow(new List<string> { pivotFrames[0] }, out int height);
                if (feet == null)
                    continue;
                var pivot = new Vector2(0.5f, (float)feet.Value / height);
                foreach (var path in frames)
                    ApplyImport(path, pivot, report);
                var sprites = frames.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).ToArray();

                RuntimeAnimatorController controller = null;
                if (sprites.Length > 1)
                {
                    if (!PropFrameTimes.TryGetValue(name, out float frameTime))
                    {
                        Debug.LogError($"{folder}: o adereço animado {name} não tem linha na tabela de tempos; sem ela o tempo por quadro seria chutado.");
                        continue;
                    }
                    WriteClip(folder, name, "loop", sprites, 1f / frameTime, true, report);
                    BuildController(folder, name, new[] { "loop" }, "loop", report);
                    controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{folder}/{name}.controller");
                }

                var boxes = Path.GetFileName(folder) == OverlayFolder ? new List<Rect>() : FootBoxes(frames[0], feet.Value);
                string art = $"{folder.Substring(ArtRoot.Length + 1)}/{name}";
                string prefabPath = $"{PropPrefabRoot}/{art}.prefab";
                PropLight? light = PropLights.TryGetValue(art, out var byArt) ? byArt
                    : PropLights.TryGetValue(name, out var byName) ? byName : (PropLight?)null;
                PropParticle? particle = PropParticles.TryGetValue(art, out var byArtParticle) ? byArtParticle : (PropParticle?)null;
                if (WritePropPrefab(prefabPath, sprites[0], controller, boxes, light, particle))
                    report.Prefabs++;
            }
        }

        // Uma caixa por trecho contínuo do pé (o torii ganha duas, e o vão fica livre), com a base na linha dos pés
        // do próprio desenho; em unidades, a partir do pivô.
        static List<Rect> FootBoxes(string path, int pivotRow)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            var alpha = texture.GetPixels32().Select(c => c.a).ToArray();
            int width = texture.width;
            Object.DestroyImmediate(texture);

            float bottom = (ArtFrames.BottomRow(alpha, width) - pivotRow) / (float)PixelsPerUnit;
            return ArtFrames.FootRuns(alpha, width, FootRows)
                .Select(run => new Rect((run.first - width / 2f) / PixelsPerUnit, bottom, (run.last - run.first + 1f) / PixelsPerUnit, ColliderHeight))
                .ToList();
        }

        // Grava o prefab só se mudou: refazer sempre trocaria os ids internos e sujaria o git diff a cada rodada.
        static bool WritePropPrefab(string path, Sprite sprite, RuntimeAnimatorController controller, List<Rect> boxes, PropLight? light, PropParticle? particle = null)
        {
            var material = AssetDatabase.LoadAssetAtPath<GameObject>(DemoPillar).GetComponent<SpriteRenderer>().sharedMaterial;
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null && SameProp(existing, sprite, material, controller, boxes, light, particle))
                return false;

            string dir = Path.GetDirectoryName(path).Replace('\\', '/');
            CreateFolders(dir);
            var go = new GameObject(Path.GetFileNameWithoutExtension(path));
            try
            {
                // Todo adereço tem colisor sólido na layer Wall (design, seção 3): é o que segura a rajada do Fujin.
                go.layer = LayerMask.NameToLayer("Wall");
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = material;
                // Ordenado pelo pé, como os personagens (design, seção 7, item 6).
                renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                foreach (var box in boxes)
                {
                    var collider = go.AddComponent<BoxCollider2D>();
                    collider.size = box.size;
                    collider.offset = box.center;
                }
                if (controller != null)
                    go.AddComponent<Animator>().runtimeAnimatorController = controller;
                if (light.HasValue)
                {
                    var source = AssetDatabase.LoadAssetAtPath<GameObject>(DemoLantern).transform.Find("Light");
                    var copy = Object.Instantiate(source.gameObject, go.transform);
                    copy.name = "Light";
                    copy.transform.localPosition = LightPosition(light.Value);
                    var lightSo = new SerializedObject(copy.GetComponents<Component>().First(c => c.GetType().Name == "Light2D"));
                    lightSo.FindProperty("m_Color").colorValue = LightColor(light.Value);
                    lightSo.ApplyModifiedPropertiesWithoutUndo();
                }
                if (particle.HasValue)
                {
                    var system = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(particle.Value.Prefab), go.transform);
                    system.name = "Particles";
                    system.transform.localPosition = particle.Value.Position;
                }
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
            return true;
        }

        static Transform DemoLight() => AssetDatabase.LoadAssetAtPath<GameObject>(DemoLantern).transform.Find("Light");

        static Vector3 LightPosition(PropLight light) =>
            light.Position.HasValue ? (Vector3)light.Position.Value : DemoLight().localPosition;

        static Color LightColor(PropLight light) =>
            light.Color ?? new SerializedObject(DemoLight().GetComponents<Component>().First(c => c.GetType().Name == "Light2D")).FindProperty("m_Color").colorValue;

        static bool SameProp(GameObject prop, Sprite sprite, Material material, RuntimeAnimatorController controller, List<Rect> boxes, PropLight? light, PropParticle? particle)
        {
            var renderer = prop.GetComponent<SpriteRenderer>();
            if (renderer == null || renderer.sprite != sprite || renderer.sharedMaterial != material || prop.layer != LayerMask.NameToLayer("Wall"))
                return false;
            var animator = prop.GetComponent<Animator>();
            if ((animator != null ? animator.runtimeAnimatorController : null) != controller)
                return false;
            var colliders = prop.GetComponents<BoxCollider2D>();
            if (colliders.Length != boxes.Count)
                return false;
            for (int i = 0; i < boxes.Count; i++)
                if (colliders[i].size != boxes[i].size || colliders[i].offset != boxes[i].center)
                    return false;
            var lightChild = prop.transform.Find("Light");
            if ((lightChild != null) != light.HasValue)
                return false;
            if (light.HasValue)
            {
                var so = new SerializedObject(lightChild.GetComponents<Component>().First(c => c.GetType().Name == "Light2D"));
                if (so.FindProperty("m_Color").colorValue != LightColor(light.Value) || lightChild.localPosition != LightPosition(light.Value))
                    return false;
            }
            var particleChild = prop.transform.Find("Particles");
            if ((particleChild != null) != particle.HasValue)
                return false;
            if (particle.HasValue && (AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromSource(particleChild.gameObject)) != particle.Value.Prefab
                || (Vector2)particleChild.localPosition != particle.Value.Position))
                return false;
            return true;
        }

        static void CreateFolders(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            CreateFolders(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // A linha mais baixa do desenho entre os quadros; nulo, com o erro no console, se um quadro estiver vazio
        // ou com a tela de outra altura.
        static int? LowestRow(List<string> frames, out int height)
        {
            int bottom = int.MaxValue;
            height = 0;
            foreach (var path in frames)
            {
                var (alphaBottom, h) = Measure(path);
                if (alphaBottom < 0)
                {
                    Debug.LogError($"{path}: imagem sem desenho; o pivô nos pés não tem de onde sair.");
                    return null;
                }
                if (height != 0 && h != height)
                {
                    Debug.LogError($"{path}: tela de altura diferente dos outros quadros da mesma animação.");
                    return null;
                }
                height = h;
                bottom = Mathf.Min(bottom, alphaBottom);
            }
            return bottom;
        }

        // O meio dos pixels desenhados da linha mais alta, em fração da largura; lido do arquivo, como o Measure.
        static float TopRowCenter(string path)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            float center = 0.5f;
            for (int y = texture.height - 1; y >= 0; y--)
            {
                int first = -1, last = -1;
                for (int x = 0; x < texture.width; x++)
                    if (texture.GetPixel(x, y).a > 0f)
                    {
                        if (first < 0)
                            first = x;
                        last = x;
                    }
                if (first < 0)
                    continue;
                center = (first + last + 1) / 2f / texture.width;
                break;
            }
            Object.DestroyImmediate(texture);
            return center;
        }

        // Lê do arquivo, e não da textura importada, para não depender do "Read/Write" nem da compressão.
        static (int bottom, int height) Measure(string path)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            var alpha = texture.GetPixels32().Select(c => c.a).ToArray();
            int result = ArtFrames.BottomRow(alpha, texture.width);
            int height = texture.height;
            Object.DestroyImmediate(texture);
            return (result, height);
        }

        static int TextureHeight(string path)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            int height = texture.height;
            Object.DestroyImmediate(texture);
            return height;
        }

        static bool SameBaseSettings(TextureImporter importer, SpriteImportMode mode) =>
            importer.textureType == TextureImporterType.Sprite
            && importer.spriteImportMode == mode
            && Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit)
            && importer.filterMode == FilterMode.Point
            && importer.textureCompression == TextureImporterCompression.Uncompressed
            && !importer.mipmapEnabled
            && importer.alphaIsTransparency
            && importer.wrapMode == TextureWrapMode.Clamp;

        static void SetBaseSettings(TextureImporter importer, SpriteImportMode mode)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = mode;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
        }

        static void ApplyImport(string path, Vector2 pivot, Report report) => ApplyImport(path, pivot, Vector4.zero, report);

        // A borda (esquerda, baixo, direita, cima, em px) é o que o modo Tiled do SpriteRenderer não repete.
        static void ApplyImport(string path, Vector2 pivot, Vector4 border, Report report)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            bool same = SameBaseSettings(importer, SpriteImportMode.Single)
                && settings.spriteAlignment == (int)SpriteAlignment.Custom
                && settings.spriteMeshType == SpriteMeshType.FullRect
                && settings.spritePivot == pivot
                && importer.spriteBorder == border;
            if (same)
                return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            // Retângulo inteiro: o recorte justo muda a malha de um quadro para outro e não ganha nada em 40 px.
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.spriteBorder = border;
            SetBaseSettings(importer, SpriteImportMode.Single);
            importer.SaveAndReimport();
            report.Textures++;
        }

        // Folha cortada em quadros iguais, da esquerda para a direita, com o pivô no centro de cada um. Os quadros
        // só são recriados se o corte mudar: recriar sorteia ids novos e sujaria o git diff a cada rodada.
        static void ApplySheet(string path, Vector2Int cell, Report report)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool settingsSame = SameBaseSettings(importer, SpriteImportMode.Multiple) && settings.spriteMeshType == SpriteMeshType.FullRect;
            if (!settingsSame)
            {
                SetBaseSettings(importer, SpriteImportMode.Multiple);
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                SetBaseSettings(importer, SpriteImportMode.Multiple);
                importer.SaveAndReimport();
            }

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            int width = TextureWidth(path), height = TextureHeight(path);
            string name = Path.GetFileNameWithoutExtension(path);
            var wanted = new List<SpriteRect>();
            for (int i = 0; i < width / cell.x; i++)
                wanted.Add(new SpriteRect
                {
                    name = $"{name}_{i}",
                    rect = new Rect(i * cell.x, height - cell.y, cell.x, cell.y),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                });

            var current = provider.GetSpriteRects();
            bool sliceSame = current.Length == wanted.Count
                && current.Zip(wanted, (a, b) => a.name == b.name && a.rect == b.rect && a.alignment == b.alignment).All(x => x);
            if (sliceSame && settingsSame)
                return;
            if (!sliceSame)
            {
                foreach (var rect in wanted)
                    rect.spriteID = GUID.Generate();
                provider.SetSpriteRects(wanted.ToArray());
                var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
                names?.SetNameFileIdPairs(wanted.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)).ToList());
                provider.Apply();
                importer.SaveAndReimport();
            }
            report.Textures++;
        }

        static int TextureWidth(string path)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            int width = texture.width;
            Object.DestroyImmediate(texture);
            return width;
        }

        static void WriteClip(string folder, string character, string animation, Sprite[] sprites, float rate, bool loop, Report report)
        {
            string dir = folder + "/Animations";
            if (!AssetDatabase.IsValidFolder(dir))
                AssetDatabase.CreateFolder(folder, "Animations");
            string path = $"{dir}/{character}_{animation}.anim";

            var keys = sprites.Select((s, i) => new ObjectReferenceKeyframe { time = i / rate, value = s }).ToArray();
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");

            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool created = clip == null;
            if (!created && SameClip(clip, binding, keys, rate, loop))
                return;
            if (created)
                clip = new AnimationClip();

            clip.frameRate = rate;
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
            clipSettings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, clipSettings);

            if (created)
                AssetDatabase.CreateAsset(clip, path);
            else
                EditorUtility.SetDirty(clip);
            report.Clips++;
        }

        static bool SameClip(AnimationClip clip, EditorCurveBinding binding, ObjectReferenceKeyframe[] keys, float rate, bool loop)
        {
            if (!Mathf.Approximately(clip.frameRate, rate) || AnimationUtility.GetAnimationClipSettings(clip).loopTime != loop)
                return false;
            var current = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            return current != null && current.Length == keys.Length
                && current.Zip(keys, (a, b) => a.value == b.value && Mathf.Approximately(a.time, b.time)).All(x => x);
        }

        // Um estado por animação, com o nome que o código toca ("walk_down", "death_left", "gust_windup"). Criado
        // uma vez: refazer o controlador sortearia ids novos para os estados e sujaria o git diff a cada rodada.
        static void BuildController(string folder, string character, IEnumerable<string> animations, string start, Report report)
        {
            string path = $"{folder}/{character}.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            bool changed = false;
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
                changed = true;
            }

            var machine = controller.layers[0].stateMachine;
            var names = animations.OrderBy(a => a).ToList();
            for (int i = 0; i < names.Count; i++)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{folder}/Animations/{character}_{names[i]}.anim");
                var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == names[i]);
                if (state == null)
                {
                    state = machine.AddState(names[i], new Vector3(300f + 250f * (i % 4), 60f * (i / 4), 0f));
                    changed = true;
                }
                if (state.motion != clip)
                {
                    state.motion = clip;
                    changed = true;
                }
            }

            // Quem nasce começa parado; nos personagens, olhando para a câmera, como o Facing.
            var startState = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == start);
            if (startState != null && machine.defaultState != startState)
            {
                machine.defaultState = startState;
                changed = true;
            }

            if (changed)
            {
                EditorUtility.SetDirty(controller);
                report.Controllers++;
            }
        }

        static void BuildOverride(string variant, string original, Report report)
        {
            string variantFolder = $"{ArtRoot}/Enemies/{variant}";
            string originalFolder = $"{ArtRoot}/Enemies/{original}";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>($"{originalFolder}/{original}.controller");
            if (!AssetDatabase.IsValidFolder(variantFolder) || controller == null)
                return;

            string path = $"{variantFolder}/{variant}.overrideController";
            var overrideController = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            bool created = overrideController == null;
            if (created)
                overrideController = new AnimatorOverrideController(controller);

            var pairs = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            overrideController.GetOverrides(pairs);
            bool changed = created || overrideController.runtimeAnimatorController != controller;
            var next = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (var pair in pairs)
            {
                string animation = pair.Key.name.Substring(original.Length + 1);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{variantFolder}/Animations/{variant}_{animation}.anim");
                if (clip == null)
                    Debug.LogError($"{variant}: falta o clipe {animation}, que o {original} tem.");
                next.Add(new KeyValuePair<AnimationClip, AnimationClip>(pair.Key, clip));
                changed |= pair.Value != clip;
            }
            if (!changed)
                return;

            overrideController.runtimeAnimatorController = controller;
            overrideController.ApplyOverrides(next);
            if (created)
                AssetDatabase.CreateAsset(overrideController, path);
            else
                EditorUtility.SetDirty(overrideController);
            report.Controllers++;
        }
    }
}
