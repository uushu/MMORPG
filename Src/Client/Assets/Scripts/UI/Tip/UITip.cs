using DG.Tweening;
using TMPro;
using UnityEngine;

public class UITip : MonoBehaviour
{

    public TMP_Text Message;
    public GameObject Tip;

    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private float enterDuration = 0.18f;
    private float displayDuration = 1f;
    private float exitDuration = 0.25f;
    private float riseDistance = 40f;

    private float displayY;
    private Sequence anim;



    private void Awake()
    {
        canvasGroup = Tip.GetComponent<CanvasGroup>();
        rect = Tip.GetComponent<RectTransform>();

        displayY = rect.anchoredPosition.y;
    }

    private void OnDisable()
    {
        anim?.Kill(false);
        anim = null;
    }

    public void Init(string msg)
    {
        anim?.Kill(false);

        Message.text = msg;
        var position = rect.anchoredPosition;

        // 原高度 - 40
        position.y = displayY - riseDistance;
        rect.anchoredPosition = position;
        Tip.SetActive(true);

        // 上移淡入
        anim = DOTween.Sequence().SetUpdate(true);
        anim.Append(rect.DOAnchorPosY(displayY, enterDuration)
                .SetEase(Ease.OutQuad))
            .Join(canvasGroup.DOFade(1f, enterDuration).SetEase(Ease.OutQuad));
        // 淡出
        anim.AppendInterval(displayDuration)
            .Append(rect.DOAnchorPosY(displayY + riseDistance, exitDuration)
                .SetEase(Ease.InQuad))
            .Join(canvasGroup.DOFade(0f, exitDuration).SetEase(Ease.InQuad))
            .OnComplete(() =>
            {
                anim = null;
                gameObject.SetActive(false);
                Destroy(gameObject);
            });
    }


}
