using UnityEngine;
using UnityEngine.EventSystems;

namespace OmniumLessons
{
    public class StickMover : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private RectTransform stickTransform;
        [SerializeField] private float movementRadius = 140f;

        public static StickMover Instance { get; private set; }
        public Vector2 InputVector { get; private set; }


        private void Awake()
        {
            Instance = this;
            ResetStick();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint))
            {
                return;
            }

            Vector2 clampedPoint = Vector2.ClampMagnitude(localPoint, movementRadius);
            stickTransform.anchoredPosition = clampedPoint;
            InputVector = clampedPoint / movementRadius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetStick();
        }

        private void OnEnable()
        {
            Instance = this;
            ResetStick();
        }

        private void OnDisable()
        {
            if (Instance == this)
                Instance = null;

            ResetStick();
        }

        private void ResetStick()
        {
            if (stickTransform != null)
                stickTransform.anchoredPosition = Vector2.zero;

            InputVector = Vector2.zero;
        }
    }
}
