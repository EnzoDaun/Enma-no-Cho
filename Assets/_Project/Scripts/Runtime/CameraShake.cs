using UnityEngine;

namespace Game.Runtime
{
    // Tremida que assenta até parar (design, seção 4). Conta em tempo real porque roda durante a pausa do acerto.
    public class CameraShake : MonoBehaviour
    {
        Vector3 basePosition;
        float duration, strength, endsAt;
        bool shaking;

        public void Shake(float duration, float strength)
        {
            // A base é capturada só no começo: um tremor novo durante outro não pode guardar a posição já deslocada.
            if (!shaking)
                basePosition = transform.position;

            this.duration = duration;
            this.strength = strength;
            endsAt = Time.unscaledTime + duration;
            shaking = true;
        }

        void LateUpdate()
        {
            if (!shaking)
                return;

            float left = endsAt - Time.unscaledTime;
            if (left <= 0f)
            {
                transform.position = basePosition;
                shaking = false;
                return;
            }

            Vector3 offset = Random.insideUnitCircle * (strength * left / duration);
            transform.position = basePosition + offset;
        }
    }
}
