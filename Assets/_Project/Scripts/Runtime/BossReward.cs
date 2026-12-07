using System.Collections;
using UnityEngine;

namespace Game.Runtime
{
    // A recompensa do chefe (design, seção 3): o Fujin solta o amuleto de vida, o Raijin o de Ki e o Oni as seis moedas.
    // Ela cai nos pés dele quando a fumaça da morte começa, no fim do clipe de morte: antes, o item apareceria embaixo
    // do corpo que ainda cai.
    public class BossReward : MonoBehaviour
    {
        [SerializeField] GameObject reward;
        [SerializeField] Animator animator;

        IBoss boss;

        void Awake()
        {
            boss = GetComponent<IBoss>();
            boss.Died += OnDied;
        }

        void OnDestroy() => boss.Died -= OnDied;

        void OnDied() => StartCoroutine(DropAtSmoke());

        IEnumerator DropAtSmoke()
        {
            // O chefe pede o clipe de morte no quadro em que morre, e o Animator só troca de estado no quadro seguinte.
            // A duração vem do estado tocando, e não de um nome repetido aqui: o clipe de morte tem um dono só.
            yield return null;
            yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
            // Filha da sala, e não do chefe: ele se desliga logo depois da fumaça, e levaria a recompensa junto.
            Instantiate(reward, transform.position, Quaternion.identity, transform.parent);
        }
    }
}
