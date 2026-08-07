using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform _rectTransform;
    private UnityEngine.UI.Image _image;
    private Canvas _canvas;
    
    private Transform _spawnParent;
    private Vector2 _startPosition;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _image = GetComponent<UnityEngine.UI.Image>();
    }

    private void Start()
    {
        _spawnParent = transform.parent;
        _startPosition = _rectTransform.anchoredPosition;
        _canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _image.color = new Color(0f, 1f, 0.78f, 0.7f);
        _image.raycastTarget = false;

        if (transform.parent != null && transform.parent.TryGetComponent<Slot>(out Slot currentSlot))
        {
            currentSlot.RemoveLetter();
        }

        if (_canvas != null)
        {
            transform.SetParent(_canvas.transform);
            transform.SetAsLastSibling();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _image.color = new Color(1f, 1f, 1f, 1f);
        _image.raycastTarget = true;

        if (_canvas != null && transform.parent == _canvas.transform)
        {
            transform.SetParent(_spawnParent);
        }
    }
}
