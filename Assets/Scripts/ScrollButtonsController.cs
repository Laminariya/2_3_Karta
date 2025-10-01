using UnityEngine;
using UnityEngine.UI;

public class ScrollButtonsController : MonoBehaviour
{
    [Header("Ссылки")]
    public ScrollRect scrollRect;

    [Header("Шаг по клику")]
    public float pixelsPerClick = 200f; // 0 = использовать normalizedStep
    [Range(0f, 1f)] public float normalizedStep = 0.1f;

    [Header("Удержание (опционально)")]
    public bool enableHold = true;
    public float pixelsPerSecond = 800f; // 0 = использовать normalizedPerSecond
    public float normalizedPerSecond = 0.5f;
    public bool useUnscaledTime = true;

    private enum Dir { None, Up, Down }
    private Dir holdDir = Dir.None;

    public void ScrollUp()
    {
        float dn = (pixelsPerClick > 0f) ? PixelsToNormalized(pixelsPerClick) : normalizedStep;
        SetVNP(scrollRect.verticalNormalizedPosition + dn);
    }

    public void ScrollDown()
    {
        float dn = (pixelsPerClick > 0f) ? PixelsToNormalized(pixelsPerClick) : normalizedStep;
        SetVNP(scrollRect.verticalNormalizedPosition - dn);
    }

    // Для удержания (привяжи через PointerDown/Up)
    public void HoldUpStart() { if (enableHold) holdDir = Dir.Up; }
    public void HoldDownStart() { if (enableHold) holdDir = Dir.Down; }
    public void HoldStop() { holdDir = Dir.None; }

    private void Update()
    {
        if (!enableHold || holdDir == Dir.None) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        float dnPerSec = (pixelsPerSecond > 0f) ? PixelsToNormalized(pixelsPerSecond) : normalizedPerSecond;
        float dn = dnPerSec * dt;

        if (holdDir == Dir.Up) SetVNP(scrollRect.verticalNormalizedPosition + dn);
        else if (holdDir == Dir.Down) SetVNP(scrollRect.verticalNormalizedPosition - dn);
    }

    private float ViewToContentScrollableHeight()
    {
        if (!scrollRect) return 0f;
        var content = scrollRect.content;
        var viewport = scrollRect.viewport ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
        if (!content || !viewport) return 0f;

        // Обновляем лэйаут перед замером размеров
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        return Mathf.Max(0f, content.rect.height - viewport.rect.height);
    }

    private float PixelsToNormalized(float pixels)
    {
        float scrollable = ViewToContentScrollableHeight();
        if (scrollable <= 0.0001f) return 0f;
        return pixels / scrollable;
    }

    private void SetVNP(float v)
    {
        if (!scrollRect) return;
        // Останавливаем инерцию, чтобы новое значение не перетёрлось
        scrollRect.StopMovement();
        scrollRect.velocity = Vector2.zero;

        // Гарантируем, что вертикальный скролл включён
        if (!scrollRect.vertical) scrollRect.vertical = true;

        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(v);
    }
}
