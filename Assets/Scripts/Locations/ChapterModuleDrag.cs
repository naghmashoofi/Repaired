using UnityEngine;
using UnityEngine.EventSystems;
public sealed class ChapterModuleDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ChapterContinuation continuation;
    [SerializeField] private RectTransform socket;
    private Vector2 start;
    public void OnBeginDrag(PointerEventData data){start=((RectTransform)transform).anchoredPosition;}
    public void OnDrag(PointerEventData data){if(RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform.parent,data.position,data.pressEventCamera,out var point))((RectTransform)transform).anchoredPosition=point;}
    public void OnEndDrag(PointerEventData data){if(!RectTransformUtility.RectangleContainsScreenPoint(socket,data.position,data.pressEventCamera) || !continuation.FitFinalModule())((RectTransform)transform).anchoredPosition=start;}
}