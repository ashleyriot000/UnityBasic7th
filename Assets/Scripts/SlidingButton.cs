using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlidingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform rt;
    public Vector2 enterPosition;
    public Vector2 exitPosition;
    public float enterScale = 1.3f;
    public Vector2 groupPos;
    public Vector2 nonGroupPos;
    public float delay = 1f;
    public float duration = 1f;
    public Ease easingType = Ease.Linear;
    public AudioClip enterClip;
    public HorizontalLayoutGroup group;

    private RectTransform _groupRt;
    private Tween _moveTween;
    private Tween _scaleTween;

    private void Awake()
    {
        if (rt == null)
        {
            rt = GetComponent<RectTransform>();
        }

        if (group == null)
        {
            group = GetComponentInParent<HorizontalLayoutGroup>();
        }

        if (group != null)
        {
            _groupRt = group.GetComponent<RectTransform>();
        }
    }

    public void Enter()
    {
        _moveTween?.Kill();
        _moveTween = rt.DOAnchorPos(enterPosition, duration)
            .SetEase(easingType)
            .SetDelay(delay)
            .SetLink(gameObject);
    }

    public Tween CreateEnterTween()
    {
        _moveTween?.Kill();
        _moveTween = rt.DOAnchorPos(enterPosition, duration)
            .SetEase(easingType)
            .SetLink(gameObject);
        return _moveTween;
    }

    public void Exit()
    {
        _moveTween?.Kill();
        _scaleTween?.Kill();
        rt.localScale = Vector3.one;
        rt.anchorMin = nonGroupPos;
        rt.anchorMax = nonGroupPos;
        rt.anchoredPosition = exitPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _scaleTween?.Kill();
        _scaleTween = rt.DOScale(enterScale, duration)
            .SetEase(easingType)
            .SetLink(gameObject)
            .OnUpdate(RebuildLayout)
            .OnComplete(RebuildLayout);

        //마우스로 가리키면 사운드 출력
        if (enterClip != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(enterClip, Camera.main.transform.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _scaleTween?.Kill();
        _scaleTween = rt.DOScale(1.0f, duration)
            .SetEase(easingType)
            .SetLink(gameObject)
            .OnUpdate(RebuildLayout)
            .OnComplete(RebuildLayout);
    }

    private void RebuildLayout()
    {
        if (group != null && group.enabled && _groupRt != null)
        {
            LayoutRebuilder.MarkLayoutForRebuild(_groupRt);
        }
    }

    private void Start()
    {
        Exit();
    }
}
