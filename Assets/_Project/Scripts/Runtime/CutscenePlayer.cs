using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Executa um roteiro de passos em ordem (design, seção 8) e pode ser pulado a qualquer momento.
    public class CutscenePlayer : MonoBehaviour
    {
        // Atores, salas e objetos que o roteiro cita pelo nome.
        [Serializable]
        public class Binding
        {
            public string id;
            public GameObject target;
        }

        public event Action Finished;

        [SerializeField] CutsceneScript script;
        [SerializeField] GameFlow flow;
        [SerializeField] DialogBox dialog;
        [SerializeField] CameraShake cameraShake;
        [SerializeField] MusicPlayer music;
        [SerializeField] AudioSource sfx;
        [SerializeField] Component globalLight;
        [SerializeField] Image overlay;
        [SerializeField] Text caption;
        [SerializeField] Text bigText;
        [SerializeField] GameObject nameWindow;
        [SerializeField] InputField nameField;
        [SerializeField] Button nameOk;
        // Letras que a fonte desenha, gravadas pelo tools/widen_font_space.py. Font.HasCharacter não
        // serve: a fonte é dinâmica e o Unity completa a letra ausente com uma fonte do sistema.
        [SerializeField] TextAsset fontCharset;
        [SerializeField] Button skipButton;
        [SerializeField] float walkSpeed = 2.5f;
        [SerializeField] List<Binding> bindings = new List<Binding>();

        readonly Dictionary<string, GameObject> targets = new Dictionary<string, GameObject>();
        Coroutine running;
        bool dialogDone;
        bool nameDone;
        Color gameAmbientColor;
        float gameAmbientIntensity;

        void Awake()
        {
            foreach (var b in bindings)
                targets[b.id] = b.target;
            skipButton.onClick.AddListener(Skip);
            nameOk.onClick.AddListener(SubmitName);
            // O campo também termina a edição quando só perde o foco; o nome vai com Enter ou com o OK.
            nameField.onEndEdit.AddListener(_ =>
            {
                var keyboard = UnityEngine.InputSystem.Keyboard.current;
                bool enter = keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
                if (enter && nameWindow.activeSelf)
                    SubmitName();
            });
            // Só letra que a fonte desenha entra no campo: letra sem glifo viraria quadrado vazio nas falas.
            nameField.characterLimit = PlayerName.MaxLength;
            nameField.onValidateInput = (text, index, c) => Drawable(c) ? c : '\0';
            Hide();
        }

        public void Play()
        {
            gameAmbientColor = (Color)LightProperty("color");
            gameAmbientIntensity = (float)LightProperty("intensity");
            overlay.color = Color.black;
            skipButton.gameObject.SetActive(true);
            dialog.Finished += OnDialogFinished;
            running = StartCoroutine(Run());
        }

        // Pular para o roteiro onde estiver, sem deixar a fala atual avançar: a caixa fecha sem disparar Finished.
        public void Skip()
        {
            if (running == null)
                return;
            StopCoroutine(running);
            End();
        }

        IEnumerator Run()
        {
            foreach (var step in script.steps)
                yield return Execute(step);
            End();
        }

        IEnumerator Execute(CutsceneStep step)
        {
            switch (step.type)
            {
                case CutsceneStepType.Room:
                    flow.ShowRoom(targets[step.target].GetComponent<RoomController>());
                    break;
                case CutsceneStepType.Fade:
                    yield return FadeOverlay(overlay.color.a, step.amount, step.duration);
                    break;
                case CutsceneStepType.Flash:
                    var dark = overlay.color;
                    overlay.color = new Color(step.color.r, step.color.g, step.color.b, 1f);
                    yield return FadeOverlay(1f, 0f, step.duration);
                    overlay.color = new Color(dark.r, dark.g, dark.b, 0f);
                    break;
                case CutsceneStepType.Wait:
                    yield return new WaitForSeconds(step.duration);
                    break;
                case CutsceneStepType.Caption:
                    yield return ShowText(caption, step.text, step.duration);
                    break;
                case CutsceneStepType.BigText:
                    yield return ShowText(bigText, step.text, step.duration);
                    break;
                case CutsceneStepType.Say:
                    dialogDone = false;
                    dialog.Begin(new[] { new DialogLine(step.speaker, step.text) });
                    while (!dialogDone)
                        yield return null;
                    break;
                case CutsceneStepType.Move:
                    var walk = MoveActor(targets[step.target].transform, step.position);
                    if (step.flag)
                        StartCoroutine(walk);
                    else
                        yield return walk;
                    break;
                case CutsceneStepType.Anim:
                    targets[step.target].GetComponent<Animator>().Play(step.text, 0, 0f);
                    break;
                case CutsceneStepType.Shake:
                    cameraShake.Shake(step.duration, step.amount);
                    break;
                case CutsceneStepType.Sound:
                    if (step.clip != null)
                        sfx.PlayOneShot(step.clip);
                    break;
                case CutsceneStepType.Music:
                    if (step.clip != null)
                        music.Play(step.clip);
                    else
                        music.Stop();
                    break;
                case CutsceneStepType.Activate:
                    targets[step.target].SetActive(step.flag);
                    break;
                case CutsceneStepType.Ambient:
                    SetAmbient(step.flag ? gameAmbientColor : step.color, step.flag ? gameAmbientIntensity : step.amount);
                    break;
                case CutsceneStepType.AskName:
                    nameDone = false;
                    nameField.text = "";
                    nameWindow.SetActive(true);
                    nameField.ActivateInputField();
                    while (!nameDone)
                        yield return null;
                    break;
            }
        }

        IEnumerator FadeOverlay(float from, float to, float duration)
        {
            var c = overlay.color;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                overlay.color = new Color(c.r, c.g, c.b, Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            overlay.color = new Color(c.r, c.g, c.b, to);
        }

        IEnumerator ShowText(Text label, string text, float duration)
        {
            label.text = text;
            label.gameObject.SetActive(true);
            yield return new WaitForSeconds(duration);
            label.gameObject.SetActive(false);
        }

        // Anda tocando o "walk" na direção do caminho, como fazem o ninja e o monge.
        IEnumerator MoveActor(Transform actor, Vector2 destination)
        {
            var animator = actor.GetComponent<Animator>();
            Vector2 start = actor.localPosition;
            Vector2 path = destination - start;
            var facing = Facing.FromVector(path.x, path.y, Direction.Down);
            if (animator != null)
                animator.Play(CharacterAnimation.State(CharacterAction.Walk, facing), 0, 0f);
            float duration = path.magnitude / walkSpeed;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                actor.localPosition = Vector2.Lerp(start, destination, t / duration);
                yield return null;
            }
            actor.localPosition = destination;
            if (animator != null)
                animator.Play(CharacterAnimation.State(CharacterAction.Idle, facing), 0, 0f);
        }

        void OnDialogFinished() => dialogDone = true;

        void SubmitName()
        {
            RunProgress.SetPlayerName(PlayerName.Clean(nameField.text, Drawable));
            nameWindow.SetActive(false);
            nameDone = true;
        }

        bool Drawable(char c) => fontCharset.text.IndexOf(c) >= 0;

        void End()
        {
            running = null;
            dialog.Finished -= OnDialogFinished;
            StopAllCoroutines();
            dialog.Close();
            Hide();
            SetAmbient(gameAmbientColor, gameAmbientIntensity);
            if (targets.TryGetValue("hud", out var hud) && hud != null)
                hud.SetActive(true);
            Finished?.Invoke();
        }

        void Hide()
        {
            overlay.color = new Color(0f, 0f, 0f, 0f);
            caption.gameObject.SetActive(false);
            bigText.gameObject.SetActive(false);
            nameWindow.SetActive(false);
            skipButton.gameObject.SetActive(false);
        }

        // A Light2D fica no módulo 2D do URP; por reflexão, o Game.Runtime não precisa referenciar o assembly dele.
        object LightProperty(string name) => globalLight.GetType().GetProperty(name).GetValue(globalLight, null);

        void SetAmbient(Color color, float intensity)
        {
            globalLight.GetType().GetProperty("color").SetValue(globalLight, color, null);
            globalLight.GetType().GetProperty("intensity").SetValue(globalLight, intensity, null);
        }
    }
}
