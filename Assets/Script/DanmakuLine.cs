using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class DanmakuLine : MonoBehaviour, IPointerClickHandler
{
    public bool IsTarget { get; private set; }

    RectTransform _rt;
    RectTransform _playArea;
    BugMiniGame _manager;
    float _speed;
    TMP_Text _text;
    Image _raycastImg;

    public void Init(BugMiniGame mgr,
                     RectTransform playArea,
                     string content,
                     bool isTarget,
                     float speed,
                     Color normalColor,
                     Color targetColor)
    {
        _manager = mgr;
        _playArea = playArea;
        _speed = speed;
        _rt = transform as RectTransform;

        _text = GetComponentInChildren<TMP_Text>();
        if (_text == null)
        {
            var goTxt = new GameObject("Text", typeof(RectTransform), typeof(TMP_Text));
            goTxt.transform.SetParent(transform, false);
            var txtRT = goTxt.transform as RectTransform;
            txtRT.anchorMin = txtRT.anchorMax = new Vector2(0, 0.5f);
            txtRT.pivot = new Vector2(0, 0.5f);
            _text = goTxt.GetComponent<TMP_Text>();
            _text.fontSize = 28;
            _text.enableWordWrapping = false;
        }

        _text.text = content;
        _text.color = isTarget ? targetColor : normalColor;
        IsTarget = isTarget;

        _raycastImg = GetComponent<Image>();
        if (_raycastImg == null) _raycastImg = gameObject.AddComponent<Image>();
        _raycastImg.color = new Color(1, 1, 1, 0);
        _raycastImg.raycastTarget = true;

        float w = Mathf.Max(150f, 20f * _text.text.Length);
        _rt.sizeDelta = new Vector2(w, 40f);
        _rt.pivot = new Vector2(0f, 0.5f);
        _rt.anchorMin = _rt.anchorMax = new Vector2(0.5f, 0.5f);
    }

    void Update()
    {
        if (_rt == null || _playArea == null) return;

        _rt.anchoredPosition += new Vector2(_speed * Time.unscaledDeltaTime, 0f);

        float halfW = _playArea.rect.width * 0.5f;
        if (_rt.anchoredPosition.x - _rt.pivot.x * _rt.sizeDelta.x > halfW + 100f)
            Destroy(gameObject);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_manager == null) return;
        _manager.OnDanmakuClicked(this, _rt.anchoredPosition);
        Destroy(gameObject);
    }
}
