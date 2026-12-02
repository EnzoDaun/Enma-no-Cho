using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEditor.Animations;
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

        // O mesmo ritmo dos clipes da demo: o andar fecha o ciclo em 0,5 s (antes 4 quadros a 8/s, agora 8 a
        // 16/s), para o passo continuar casando com a velocidade de andar; a pose única dura 1 s, como lá.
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
            AssetDatabase.SaveAssets();
            Debug.Log($"Arte própria: {report.Textures} imagens reimportadas, {report.Clips} clipes e {report.Controllers} controladores gravados.");
        }

        [MenuItem(MenuPath, true)]
        static bool CanImport() => !EditorApplication.isPlayingOrWillChangePlaymode;

        class Report
        {
            public int Textures, Clips, Controllers;
        }

        static IEnumerable<string> CharacterFolders()
        {
            if (AssetDatabase.IsValidFolder(ArtRoot + "/Ninja"))
                yield return ArtRoot + "/Ninja";
            if (AssetDatabase.IsValidFolder(ArtRoot + "/Enemies"))
                foreach (var sub in AssetDatabase.GetSubFolders(ArtRoot + "/Enemies").OrderBy(s => s))
                    yield return sub;
        }

        static void ImportCharacter(string folder, Report report)
        {
            string character = Path.GetFileName(folder);
            var pngs = Directory.GetFiles(folder, "*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p).ToList();
            var groups = pngs.GroupBy(p => ArtFrames.Animation(Path.GetFileNameWithoutExtension(p)));

            foreach (var group in groups)
            {
                if (Stills.Contains(group.Key))
                {
                    foreach (var path in group)
                        ApplyImport(path, new Vector2(0.5f, 0.5f), report);
                    continue;
                }

                // Os pés de uma animação ficam numa linha só: medidos quadro a quadro, o balanço do andar sumiria.
                var frames = group.ToList();
                int bottom = int.MaxValue, height = 0;
                foreach (var path in frames)
                {
                    var (alphaBottom, h) = Measure(path);
                    if (alphaBottom < 0)
                    {
                        Debug.LogError($"{path}: imagem sem desenho; o pivô nos pés não tem de onde sair.");
                        return;
                    }
                    if (height != 0 && h != height)
                    {
                        Debug.LogError($"{path}: tela de altura diferente dos outros quadros de {group.Key}.");
                        return;
                    }
                    height = h;
                    bottom = Mathf.Min(bottom, alphaBottom);
                }

                // No x, o centro da tela: as telas maiores são a do parado com a mesma folga dos dois lados.
                var pivot = new Vector2(0.5f, (float)bottom / height);
                foreach (var path in frames)
                    ApplyImport(path, pivot, report);

                var sprites = frames.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).ToArray();
                WriteClip(folder, character, group.Key, sprites, report);
            }

            if (!VariantOf.ContainsKey(character))
                BuildController(folder, character, groups.Select(g => g.Key).Where(k => !Stills.Contains(k)), report);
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

        static void ApplyImport(string path, Vector2 pivot, Report report)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            bool same = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit)
                && importer.filterMode == FilterMode.Point
                && importer.textureCompression == TextureImporterCompression.Uncompressed
                && !importer.mipmapEnabled
                && importer.alphaIsTransparency
                && importer.wrapMode == TextureWrapMode.Clamp
                && settings.spriteAlignment == (int)SpriteAlignment.Custom
                && settings.spriteMeshType == SpriteMeshType.FullRect
                && settings.spritePivot == pivot;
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
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            report.Textures++;
        }

        static void WriteClip(string folder, string character, string animation, Sprite[] sprites, Report report)
        {
            string dir = folder + "/Animations";
            if (!AssetDatabase.IsValidFolder(dir))
                AssetDatabase.CreateFolder(folder, "Animations");
            string path = $"{dir}/{character}_{animation}.anim";

            string action = animation.Split('_')[0];
            bool loop = LoopActions.Contains(action);
            float rate = sprites.Length > 1 ? WalkFrameRate : SingleFrameRate;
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

        // Um estado por animação, com o nome que o código toca ("walk_down", "death_left"). Criado uma vez: refazer o
        // controlador sortearia ids novos para os estados e sujaria o git diff a cada rodada.
        static void BuildController(string folder, string character, IEnumerable<string> animations, Report report)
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

            // Quem nasce parado olhando para a câmera: o mesmo estado de partida do Facing.
            string start = names.Contains("idle_down") ? "idle_down" : names.Contains("idle") ? "idle" : null;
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
