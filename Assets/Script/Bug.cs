using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Image))]
public class Bug : MonoBehaviour, IPointerClickHandler
{
    public static event Action<Bug> OnAnyBugKilled;

    RectTransform _rt;
    RectTransform _moveArea;

    float _speed = 240f;
    float _padding = 20f;
    Vector2 _vel;
    float _jitter = 40f;

    void Awake()
    {
        _rt = transform as RectTransform;
        var img = GetComponent<Image>();
        img.raycastTarget = true;
        if (img.sprite == null) img.color = new Color(1f, 0.25f, 0.25f, 1f);
    }

    public void Configure(RectTransform area, float bugSpeed, float edgePadding)
    {
        _moveArea = area;
        _speed = Mathf.Max(20f, bugSpeed);
        _padding = Mathf.Max(0f, edgePadding);

        float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        _vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * _speed;
    }

    void Update()
    {
        if (_moveArea == null) return;

        float dt = Time.unscaledDeltaTime;
        Vector2 jitter = UnityEngine.Random.insideUnitCircle * _jitter;

        Vector2 pos = _rt.anchoredPosition + (_vel + jitter) * dt;

        Rect r = _moveArea.rect;
        float halfW = r.width * 0.5f - _padding - _rt.rect.width * 0.5f;
        float halfH = r.height * 0.5f - _padding - _rt.rect.height * 0.5f;

        if (pos.x > halfW) { pos.x = halfW; _vel.x = -Mathf.Abs(_vel.x); }
        if (pos.x < -halfW) { pos.x = -halfW; _vel.x = Mathf.Abs(_vel.x); }
        if (pos.y > halfH) { pos.y = halfH; _vel.y = -Mathf.Abs(_vel.y); }
        if (pos.y < -halfH) { pos.y = -halfH; _vel.y = Mathf.Abs(_vel.y); }

        _rt.anchoredPosition = pos;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnAnyBugKilled?.Invoke(this);
        Destroy(gameObject);
    }
}
