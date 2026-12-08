using System.Collections;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O selo do torii da saída das arenas do Fujin e do Raijin (design, seção 3): com o chefe vivo, a corda fecha o vão;
    // quando ele morre, ela queima, e só então a saída abre. Levar do torii ao santuário é do fluxo (MU-07).
    // Fica num filho da arena que o RoomBuilder não recria; o selo e a borda ele recria a cada montagem, e por isso são
    // achados ao começar, e não guardados no prefab.
    [RequireComponent(typeof(BoxCollider2D))]
    public class ArenaSeal : MonoBehaviour
    {
        // O fogo do conjunto de arte (FX/Flam), uma chama por tile da passagem: na corda de três tiles do Raijin, uma
        // chama só no meio deixaria as pontas intactas.
        [SerializeField] Sprite[] fireFrames;
        // A corda escurece e some enquanto o fogo toca; a saída abre no fim, para o ninja não passar pela corda acesa.
        [SerializeField] float burnTime = 0.6f;
        [SerializeField] Color burntColor = new Color(0.15f, 0.08f, 0.05f, 1f);
        // A altura do colisor do vão: meio tile basta para o ninja parar, sem invadir o chão da arena.
        [SerializeField] float blockerHeight = 0.5f;

        BoxCollider2D blocker;
        SpriteRenderer seal;
        IBoss boss;
        readonly List<BoxCollider2D> passage = new List<BoxCollider2D>();

        public bool Open { get; private set; }

        void Start()
        {
            var room = transform.parent;
            blocker = GetComponent<BoxCollider2D>();
            var sealObject = room.Find("Props/torii_seal");
            var border = room.Find("Border");
            if (sealObject == null || border == null)
            {
                Debug.LogError($"Enma: {room.name} sem o selo do torii ou sem a borda; a saída fica fechada.");
                return;
            }
            seal = sealObject.GetComponent<SpriteRenderer>();
            FindPassage(border, sealObject.position);

            // O colisor cobre a largura da passagem, nos pés do torii, onde fica a corda.
            transform.position = new Vector3(sealObject.position.x, sealObject.position.y, transform.position.z);
            blocker.size = new Vector2(passage.Count, blockerHeight);
            blocker.offset = new Vector2(0f, blockerHeight / 2f);

            // Sem chefe na sala, o selo fica fechado: nada abriria a saída de uma arena montada pela metade.
            boss = room.GetComponentInChildren<IBoss>(true);
            if (boss != null)
                boss.Died += OnBossDied;
        }

        void OnDestroy()
        {
            if (boss != null)
                boss.Died -= OnBossDied;
        }

        // A borda de cima são as caixas de 1 tile de largura mais altas; as dos lados são finas e as de baixo, mais baixas.
        void FindPassage(Transform border, Vector3 sealAt)
        {
            var top = new List<BoxCollider2D>();
            float highest = float.MinValue;
            foreach (var box in border.GetComponents<BoxCollider2D>())
                if (Mathf.Approximately(box.size.x, 1f))
                    highest = Mathf.Max(highest, box.offset.y);
            foreach (var box in border.GetComponents<BoxCollider2D>())
                if (Mathf.Approximately(box.size.x, 1f) && Mathf.Approximately(box.offset.y, highest))
                    top.Add(box);

            var centers = new List<float>();
            foreach (var box in top)
                centers.Add(box.offset.x);
            float sealX = border.InverseTransformPoint(sealAt).x;
            foreach (int i in PassageRun.Find(centers, sealX))
                passage.Add(top[i]);
            if (passage.Count == 0)
                Debug.LogError($"Enma: o selo de {border.parent.name} não fica sobre a borda de cima; a saída fica fechada.");
        }

        void OnBossDied() => StartCoroutine(Burn());

        IEnumerator Burn()
        {
            if (seal != null)
            {
                foreach (var box in passage)
                {
                    var at = box.transform.TransformPoint(new Vector3(box.offset.x, 0f, 0f));
                    FxSprite.Play(fireFrames, burnTime / fireFrames.Length, new Vector2(at.x, seal.bounds.center.y), sortingOrder: seal.sortingOrder + 1);
                }
                var start = seal.color;
                var end = new Color(burntColor.r, burntColor.g, burntColor.b, 0f);
                for (float t = 0f; t < burnTime; t += Time.deltaTime)
                {
                    // Escurece na primeira metade e some na segunda: some de uma vez, a corda pareceria desligar.
                    float k = t / burnTime;
                    var dark = Color.Lerp(start, burntColor, Mathf.Clamp01(k * 2f));
                    seal.color = Color.Lerp(dark, end, Mathf.Clamp01(k * 2f - 1f));
                    yield return null;
                }
                seal.enabled = false;
            }
            blocker.enabled = false;
            foreach (var box in passage)
                box.enabled = false;
            Open = true;
        }
    }
}
