using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent, RequireComponent(typeof(Button))]
public class DoughButtonSquish : MonoBehaviour, IPointerDownHandler,
    IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler
{
    [SerializeField] private Vector2 pressedScale = new Vector2(1.04f, 0.82f);
    [SerializeField] private Vector2 reboundScale = new Vector2(0.98f, 1.08f);
    [SerializeField, Min(0.01f)] private float pressDuration = 0.06f;
    [SerializeField, Min(0.01f)] private float reboundDuration = 0.09f;
    [SerializeField, Min(0.01f)] private float settleDuration = 0.16f;

    private Button button;
    private RectTransform hitArea;
    private Graphic[] graphics;
    private bool[] raycastStates;
    private Vector3 restScale;
    private Vector2 currentScale = Vector2.one;
    private bool held, usingHitArea;
    private int pointerId;

    private bool CanAnimate => isActiveAndEnabled && button != null &&
        button.isActiveAndEnabled && button.IsInteractable();

    private void Awake()
    {
        button = GetComponent<Button>();
        restScale = transform.localScale;
        graphics = GetComponentsInChildren<Graphic>(true);
        raycastStates = new bool[graphics.Length];

        // One invisible click area replaces all the background-copying code.
        var obj = new GameObject("Squish Hit Area", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        obj.layer = gameObject.layer;
        hitArea = (RectTransform)obj.transform;
        hitArea.SetParent(transform, false);
        hitArea.anchorMin = Vector2.zero;
        hitArea.anchorMax = Vector2.one;
        hitArea.pivot = ((RectTransform)transform).pivot;
        hitArea.sizeDelta = Vector2.zero;
        hitArea.anchoredPosition = Vector2.zero;
        obj.GetComponent<Image>().color = Color.clear;
        obj.GetComponent<LayoutElement>().ignoreLayout = true;
        obj.SetActive(false);
    }

    private void OnEnable()
    {
        if (hitArea == null) return;
        for (int i = 0; i < graphics.Length; i++)
        {
            if (graphics[i] == null) continue;
            raycastStates[i] = graphics[i].raycastTarget;
            graphics[i].raycastTarget = false;
        }
        hitArea.gameObject.SetActive(true);
        usingHitArea = true;
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (held || data.button != PointerEventData.InputButton.Left || !CanAnimate) return;
        held = true;
        pointerId = data.pointerId;
        Play(Tween(pressedScale, pressDuration));
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (!held || data.pointerId != pointerId ||
            data.button != PointerEventData.InputButton.Left) return;
        held = false;
        bool inside = RectTransformUtility.RectangleContainsScreenPoint(
            hitArea, data.position, data.pressEventCamera);
        Play(inside && CanAnimate ? Bounce(pressDuration * 0.5f) : Tween(Vector2.one, settleDuration));
    }

    public void OnPointerEnter(PointerEventData data)
    {
        if (held && data.pointerId == pointerId && CanAnimate)
            Play(Tween(pressedScale, pressDuration));
    }

    public void OnPointerExit(PointerEventData data)
    {
        if (held && data.pointerId == pointerId)
            Play(Tween(Vector2.one, settleDuration));
    }

    public void OnSubmit(BaseEventData data)
    {
        if (CanAnimate) Play(Bounce(pressDuration));
    }

    private void Play(IEnumerator animation)
    {
        StopAllCoroutines();
        if (!isActiveAndEnabled) return;
        if (currentScale == Vector2.one) restScale = transform.localScale;
        StartCoroutine(animation);
    }

    private IEnumerator Bounce(float squeezeTime)
    {
        yield return Tween(pressedScale, squeezeTime);
        yield return Tween(reboundScale, reboundDuration);
        yield return Tween(Vector2.one, settleDuration);
    }

    private IEnumerator Tween(Vector2 target, float duration)
    {
        Vector2 start = currentScale;
        float elapsed = 0f;
        duration = Mathf.Max(0.001f, duration);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            ApplyScale(Vector2.Lerp(start, target, t));
            yield return null;
        }
        ApplyScale(target);
    }

    private void ApplyScale(Vector2 scale)
    {
        scale = new Vector2(Mathf.Max(0.01f, scale.x), Mathf.Max(0.01f, scale.y));
        currentScale = scale;
        // Scale all existing graphics together, including the backing and shadow.
        transform.localScale = Vector3.Scale(restScale, new Vector3(scale.x, scale.y, 1f));
        // Cancel the animation on the click area so its bounds stay steady.
        if (hitArea != null) hitArea.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f);
    }

    private void Restore()
    {
        StopAllCoroutines();
        held = false;
        if (currentScale != Vector2.one) ApplyScale(Vector2.one);
    }

    private void LateUpdate() { if (held && !CanAnimate) Restore(); }
    private void OnApplicationFocus(bool focused) { if (!focused) Restore(); }

    private void OnDisable()
    {
        Restore();
        if (!usingHitArea) return;
        for (int i = 0; i < graphics.Length; i++)
            if (graphics[i] != null) graphics[i].raycastTarget = raycastStates[i];
        if (hitArea != null) hitArea.gameObject.SetActive(false);
        usingHitArea = false;
    }

    private void OnDestroy()
    {
        if (hitArea != null) Destroy(hitArea.gameObject);
    }
}
