using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Os créditos têm um dono só (design, seções 1 e 11): o botão Créditos do menu e os créditos do final leem o mesmo
    // texto. Com uma cópia em cada cena, uma licença nova entraria numa e faltaria na outra.
    [RequireComponent(typeof(Text))]
    public class CreditsText : MonoBehaviour
    {
        [SerializeField] TextAsset credits;

        void Awake() => GetComponent<Text>().text = credits.text;
    }
}
