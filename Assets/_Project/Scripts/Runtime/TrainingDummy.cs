using UnityEngine;

namespace Game.Runtime
{
    // O boneco de palha do santuário (design, seção 3): serve para testar armas, Força e poderes. Leva golpe, pisca com
    // o hit da arte própria e mostra o número do dano por cima; não tem vida, e por isso nunca morre. É o único que
    // mostra o número: nos inimigos ele poluiria a luta.
    public class TrainingDummy : MonoBehaviour, IDamageable
    {
        [SerializeField] SpriteRenderer body;
        // hit_00 a hit_06; o boneco não tem idle, e o hit_00 é o parado.
        [SerializeField] Sprite[] hitFrames;
        [SerializeField] float frameTime = 0.06f;
        // Onde o número nasce, acima do pé: a cabeça do boneco fica a cerca de 1,6.
        [SerializeField] float numberHeight = 2f;

        Hud hud;
        float hitAt = float.NegativeInfinity;

        void Awake() => hud = FindAnyObjectByType<Hud>(FindObjectsInactive.Include);

        // Sem empurrão: o boneco é fincado no ringue.
        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
        {
            hitAt = Time.time;
            if (hud != null)
                hud.ShowDamage(transform.position + Vector3.up * numberHeight, amount);
        }

        // Cada golpe recomeça o piscar do primeiro quadro: golpes seguidos não esperam o anterior acabar. O tempo é
        // comparado antes de dividir: sem golpe ainda, ele é infinito, e o índice viraria negativo.
        void Update()
        {
            float elapsed = Time.time - hitAt;
            int frame = elapsed < frameTime * (hitFrames.Length - 1) ? Mathf.FloorToInt(elapsed / frameTime) + 1 : 0;
            body.sprite = hitFrames[frame];
        }
    }
}
