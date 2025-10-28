using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[DisallowMultipleComponent]
public class BGVideoWindow : MonoBehaviour
{
    [Header("UI Target")]
    public RawImage targetImage;

    [Header("Video Source")]
    public bool useURL = false;
    public string videoURL;
    public VideoClip videoClip;

    [Header("Playback")]
    public bool playOnEnable = true;
    public bool loop = true;
    public bool muteAudio = false;

    [Header("Render Target")]
    public bool autoCreateRenderTexture = true;
    public int fallbackWidth = 1280;
    public int fallbackHeight = 720;

    [Header("Optional")]
    public AudioSource audioOutput;

    private VideoPlayer _player;
    private RenderTexture _rt;
    private bool _ownsRT = false;

    void Reset() { targetImage = GetComponent<RawImage>(); }

    void Awake()
    {
        if (targetImage) targetImage.raycastTarget = false;

        _player = GetComponent<VideoPlayer>();
        if (!_player) _player = gameObject.AddComponent<VideoPlayer>();
        _player.playOnAwake = false;
        _player.isLooping = loop;
        _player.audioOutputMode = (audioOutput ? VideoAudioOutputMode.AudioSource : VideoAudioOutputMode.None);
        if (audioOutput) _player.SetTargetAudioSource(0, audioOutput);

        _player.renderMode = VideoRenderMode.RenderTexture;
        _player.waitForFirstFrame = true;
        _player.prepareCompleted += OnVideoPrepared;
    }

    void OnEnable() { if (playOnEnable) Play(); }
    void OnDisable() { Stop(); }

    public void Play()
    {
        if (useURL)
        {
            if (string.IsNullOrEmpty(videoURL)) { Debug.LogWarning("[BGVideoWindow] videoURL 未设置"); return; }
            _player.source = VideoSource.Url; _player.url = videoURL;
        }
        else
        {
            if (!videoClip) { Debug.LogWarning("[BGVideoWindow] videoClip 未设置"); return; }
            _player.source = VideoSource.VideoClip; _player.clip = videoClip;
        }
        _player.isLooping = loop;
        _player.Prepare();
    }

    public void Stop()
    {
        if (_player && _player.isPlaying) _player.Stop();
        if (_rt && _ownsRT)
        {
            _player.targetTexture = null;
            _rt.Release(); Destroy(_rt); _rt = null; _ownsRT = false;
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        int maxTex = SystemInfo.maxTextureSize > 0 ? SystemInfo.maxTextureSize : 8192;
        int w = (int)(vp.width > 0u ? vp.width : (uint)fallbackWidth);
        int h = (int)(vp.height > 0u ? vp.height : (uint)fallbackHeight);
        w = Mathf.Clamp(w, 1, maxTex);
        h = Mathf.Clamp(h, 1, maxTex);

        if (autoCreateRenderTexture)
        {
            if (_rt) { _rt.Release(); Destroy(_rt); }
            _rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
            _rt.Create(); _ownsRT = true;
            vp.targetTexture = _rt;
            if (targetImage) targetImage.texture = _rt;
        }
        else
        {
            if (targetImage && targetImage.texture is RenderTexture rtExisting)
                vp.targetTexture = rtExisting;
            else
                Debug.LogWarning("[BGVideoWindow] 未开启自动创建且未提供 RenderTexture");
        }

        if (audioOutput) audioOutput.mute = muteAudio;
        if (targetImage) targetImage.enabled = true;
        vp.Play();
    }
}
