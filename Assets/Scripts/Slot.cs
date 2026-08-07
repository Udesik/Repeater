using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Transform _point;

    public string Name { get; private set; }

    public void OnDrop(PointerEventData eventData)
    {
        // 1. Проверяем, что мы вообще что-то притащили
        if (eventData.pointerDrag == null) return;

        // 2. ЗАЩИТА: Если внутри этого слота уже есть дети (буквы), игнорируем новый дроп
        if (transform.childCount > 1)
        {
            Debug.Log("Слот уже занят другой буквой!");
            return; 
        }

        // 3. Получаем RectTransform притащенной буквы
        RectTransform draggedRect = eventData.pointerDrag.GetComponent<RectTransform>();
        
        if (draggedRect != null)
        {
            // Устанавливаем этот слот в качестве родителя
            draggedRect.SetParent(this.transform);
            
            // Намертво центрируем объект внутри слота
            draggedRect.transform.position = _point.position;// Сброс масштаба под размер слота

            // Записываем значение буквы для проверки слова
            if (eventData.pointerDrag.TryGetComponent<Letter>(out Letter letter))
            {
                Name = letter.Let;
            }
        }
    }

    public void RemoveLetter()
    {
        Name = string.Empty; // Слот снова свободен
    }

}
