using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Um ícone da pausa: com o mouse em cima, a linha do PauseItems diz o que o item faz; ao sair, volta ao poder.
    [RequireComponent(typeof(Image))]
    public class PauseTip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        PauseItems owner;
        string description;

        public void Show(PauseItems items, Sprite icon, string text)
        {
            owner = items;
            description = text;
            GetComponent<Image>().sprite = icon;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (owner != null)
                owner.Hover(description);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (owner != null)
                owner.Unhover();
        }
    }
}
