using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

public class SlidingPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform rt;
    public Vector3 enterPosition;
    public Vector3 exitPosition;
    public float duration = 1f;
    public Ease easingType = Ease.Linear;
    public SlidingButton[] buttons;
    public HorizontalLayoutGroup group;
    public Image arrow;

    private Sequence _panelSequence;

    private void Awake()
    {
        if (group != null)
        {
            group.enabled = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _panelSequence?.Kill();

        bool alreadyAligned = group != null && group.enabled;

        _panelSequence = DOTween.Sequence().SetLink(gameObject);
        _panelSequence.Append(rt.DOAnchorPos(enterPosition, duration).SetEase(easingType));
        if (arrow != null)
        {
            _panelSequence.Join(arrow.DOFade(0f, duration).SetEase(easingType));
        }
        _panelSequence.AppendCallback(OnPanelEntered);

        if (alreadyAligned)
        {
            return;
        }

        if (buttons != null && buttons.Length > 0)
        {
            Sequence buttonsSeq = DOTween.Sequence();
            foreach (SlidingButton b in buttons)
            {
                if (b != null)
                {
                    buttonsSeq.Insert(b.delay, b.CreateEnterTween());
                }
            }
            _panelSequence.Append(buttonsSeq);
        }

        _panelSequence.OnComplete(EnableGroup);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _panelSequence?.Kill();

        if (arrow != null)
        {
            arrow.enabled = true;
        }

        _panelSequence = DOTween.Sequence().SetLink(gameObject);
        _panelSequence.Append(rt.DOAnchorPos(exitPosition, duration).SetEase(easingType));
        if (arrow != null)
        {
            _panelSequence.Join(arrow.DOFade(1f, duration).SetEase(easingType));
        }
        _panelSequence.OnComplete(ExitButtons);
    }

    private void OnPanelEntered()
    {
        if (arrow != null)
        {
            arrow.enabled = false;
        }
    }

    private void ExitButtons()
    {
        if (arrow != null)
        {
            arrow.enabled = true;
        }

        if (group != null)
        {
            group.enabled = false;
        }

        if (buttons == null)
        {
            return;
        }

        foreach (SlidingButton b in buttons)
        {
            if (b != null)
            {
                b.Exit();
            }
        }
    }

    private void EnableGroup()
    {
        if (group != null)
        {
            group.enabled = true;
        }
    }


    private void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }
}
