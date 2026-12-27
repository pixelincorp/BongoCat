using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.EventSystems
{
    public interface IEventSystemHandler { }

    public interface IPointerDownHandler : IEventSystemHandler
    {
        void OnPointerDown(PointerEventData eventData);
    }

    public interface IPointerUpHandler : IEventSystemHandler
    {
        void OnPointerUp(PointerEventData eventData);
    }

    public interface IPointerEnterHandler : IEventSystemHandler
    {
        void OnPointerEnter(PointerEventData eventData);
    }

    public interface IPointerExitHandler : IEventSystemHandler
    {
        void OnPointerExit(PointerEventData eventData);
    }

    public interface IBeginDragHandler : IEventSystemHandler
    {
        void OnBeginDrag(PointerEventData eventData);
    }

    public interface IDragHandler : IEventSystemHandler
    {
        void OnDrag(PointerEventData eventData);
    }

    public interface IEndDragHandler : IEventSystemHandler
    {
        void OnEndDrag(PointerEventData eventData);
    }

    public class BaseEventData { }

    public class PointerEventData : BaseEventData
    {
        public enum InputButton
        {
            Left = 0
        }

        public InputButton button { get; set; }
        public Vector2 position { get; set; }
        public Camera pressEventCamera { get; }
    }

    public class UIBehaviour : MonoBehaviour { }

    public class EventSystem : UIBehaviour
    {
        public static EventSystem current { get; set; }
        public GameObject currentSelectedGameObject => null;
    }
}

namespace UnityEngine.UI
{
    public abstract class Graphic : UIBehaviour
    {
        public Color color { get; set; }
        public bool raycastTarget { get; set; }
        public RectTransform rectTransform => null;
    }

    public abstract class MaskableGraphic : Graphic { }

    public class Image : MaskableGraphic
    {
        public enum Type
        {
            Simple = 0,
            Sliced = 1
        }

        public Sprite sprite { get; set; }
        public Type type { get; set; }
    }

    public class Text : MaskableGraphic
    {
        public Font font { get; set; }
        public int fontSize { get; set; }
        public FontStyle fontStyle { get; set; }
        public TextAnchor alignment { get; set; }
        public bool supportRichText { get; set; }
        public HorizontalWrapMode horizontalOverflow { get; set; }
        public VerticalWrapMode verticalOverflow { get; set; }
        public string text { get; set; }
    }

    public struct ColorBlock
    {
        public Color normalColor { get; set; }
        public Color highlightedColor { get; set; }
        public Color pressedColor { get; set; }
        public Color selectedColor { get; set; }
        public float fadeDuration { get; set; }
    }

    public class Selectable : UIBehaviour
    {
        public enum Transition
        {
            None = 0,
            ColorTint = 1
        }

        public Transition transition { get; set; }
        public ColorBlock colors { get; set; }
        public Graphic targetGraphic { get; set; }
        public bool interactable { get; set; }
    }

    public class Button : Selectable
    {
        public class ButtonClickedEvent : UnityEvent { }
        public ButtonClickedEvent onClick { get; set; }
    }

    public class InputField : Selectable
    {
        public enum ContentType
        {
            Standard = 0,
            IntegerNumber = 2,
            DecimalNumber = 3
        }

        public class OnChangeEvent : UnityEvent<string> { }
        public class EndEditEvent : UnityEvent<string> { }

        public Text textComponent { get; set; }
        public string text { get; set; }
        public int characterLimit { get; set; }
        public ContentType contentType { get; set; }
        public bool customCaretColor { get; set; }
        public Color caretColor { get; set; }
        public int caretWidth { get; set; }
        public Color selectionColor { get; set; }
        public OnChangeEvent onValueChanged { get; set; }
        public EndEditEvent onEndEdit { get; set; }
    }

    public class GraphicRaycaster : UIBehaviour { }
}

