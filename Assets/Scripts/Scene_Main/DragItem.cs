using UnityEngine;
using UnityEngine.EventSystems; // Bắt buộc phải có thư viện này để xử lý UI


public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 originalPosition;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Tìm Canvas cha để tính toán tỉ lệ màn hình chính xác
        canvas = GetComponentInParent<Canvas>();
    }

    // 1. Khi bắt đầu kéo
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Lưu lại vị trí neo ban đầu (AnchoredPosition dùng cho UI chuẩn hơn Position thường)
        originalPosition = rectTransform.anchoredPosition;
    }

    // 2. Trong quá trình kéo
    public void OnDrag(PointerEventData eventData)
    {
        // Di chuyển vật thể theo độ lệch của chuột (delta)
        // Chia cho scaleFactor để chuột di chuyển khớp với độ phân giải màn hình
        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    // 3. Khi thả chuột ra
    public void OnEndDrag(PointerEventData eventData)
    {
        // Trả về vị trí cũ
        rectTransform.anchoredPosition = originalPosition;
    }
}
