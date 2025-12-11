using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class VideoCutsceneController : MonoBehaviour
{
    public static VideoCutsceneController Instance { get; private set; }

    [Header("UI hiển thị video")]
    public GameObject uiVideoRoot;   // GameObject VideoCanvas
    public CanvasGroup canvasGroup;  // CanvasGroup trên VideoCanvas
    public VideoPlayer videoPlayer;  // VideoPlayer trên VideImage
    public KeyCode skipKey = KeyCode.Space;

    [Header("Thời gian fade")]
    public float fadeInTime = 0.3f;
    public float fadeOutTime = 0.3f;

    private bool isPlaying = false;
    private Action onDone;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Ẩn UI video lúc mới vào game, controller KHÔNG bị tắt vì nó là object riêng
        if (uiVideoRoot != null)
            uiVideoRoot.SetActive(false);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void PlayVideo(VideoClip clip, Action onFinished = null)
    {
        if (clip == null)
        {
            Debug.LogError("VideoCutsceneController: Chưa gán VideoClip!");
            return;
        }

        if (isPlaying)
        {
            Debug.Log("VideoCutsceneController: Đang phát video khác.");
            return;
        }

        onDone = onFinished;
        StartCoroutine(CoPlayVideo(clip));
    }

    private IEnumerator CoPlayVideo(VideoClip clip)
    {
        isPlaying = true;
        PauseController.SetPause(true);

        // Bật UI
        uiVideoRoot.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = true;

        // Gán clip cho VideoPlayer
        videoPlayer.clip = clip;
        videoPlayer.isLooping = false;
        videoPlayer.Play();

        // Fade in
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeInTime);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Đợi đến khi video chạy xong hoặc người chơi bấm phím skip
        while (videoPlayer.isPlaying && !Input.GetKeyDown(skipKey))
        {
            yield return null;
        }

        videoPlayer.Stop();

        // Fade out
        t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeOutTime);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        uiVideoRoot.SetActive(false);
        PauseController.SetPause(false);

        isPlaying = false;
        onDone?.Invoke();
    }
}
