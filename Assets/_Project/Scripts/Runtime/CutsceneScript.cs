using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    public enum CutsceneStepType
    {
        Room,       // target: sala (GameFlow.ShowRoom)
        Fade,       // amount: alfa final do escuro; duration
        Flash,      // color; duration; flag = não esperar
        Wait,       // duration
        Caption,    // text no alto da tela; duration
        BigText,    // text grande no centro; duration
        Say,        // speaker + text na caixa de diálogo; espera o clique
        Move,       // target anda até position (local à sala); duration; flag = não esperar
        Anim,       // target toca o estado text no Animator
        Shake,      // duration; amount = força
        Sound,      // clip
        Music,      // clip, ou nenhum para silêncio
        Activate,   // target liga (flag) ou desliga
        Ambient,    // color + amount da luz global; flag = voltar à do jogo
        AskName,    // campo do nome; espera o OK
    }

    // Um passo do roteiro. Cada tipo usa só alguns campos (veja o enum); os outros ficam vazios.
    [Serializable]
    public class CutsceneStep
    {
        public CutsceneStepType type;
        public string target;
        public Speaker speaker;
        [TextArea] public string text;
        public float duration;
        public float amount;
        public Vector2 position;
        public Color color = Color.black;
        public bool flag;
        public AudioClip clip;
    }

    // Roteiro de uma cena (design, seção 8): os passos e os textos ficam neste asset, editável fora
    // do código. Mora num arquivo próprio porque o Unity só salva ScriptableObject com classe de mesmo nome.
    [CreateAssetMenu(menuName = "Enma/Cutscene Script")]
    public class CutsceneScript : ScriptableObject
    {
        public List<CutsceneStep> steps = new List<CutsceneStep>();
    }
}
