using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;


public class CutsceneBlackout : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public TMP_Text mainText;
    public TMP_Text hintText;
    public float fadeDuration = 0.5f;
    public float typeSpeed = 0.03f;
    public KeyCode advanceKey = KeyCode.Space;

    void Awake()
    {
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;   // ẩn hẳn lúc mới vào game
    }

    public void PlayLines(List<string> lines, System.Action onDone = null)
    {
        StopAllCoroutines();
        gameObject.SetActive(true);          // bật canvas trước
        StartCoroutine(CoPlay(lines, onDone));
    }

    IEnumerator CoPlay(List<string> lines, System.Action onDone)
    {
        var oldPause = PauseController.IsGamePaused;
        PauseController.SetPause(true);

        hintText.gameObject.SetActive(false);
        yield return Fade(0f, 1f, fadeDuration);

        foreach (var line in lines)
        {
            mainText.text = "";
            foreach (char c in line)
            {
                mainText.text += c;
                yield return new WaitForSecondsRealtime(typeSpeed);
            }

            hintText.gameObject.SetActive(true);
            yield return new WaitUntil(() => Input.GetKeyDown(advanceKey));
            hintText.gameObject.SetActive(false);
        }

        yield return Fade(1f, 0f, fadeDuration);
        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);

        PauseController.SetPause(oldPause);
        onDone?.Invoke();
    }

    IEnumerator Fade(float a, float b, float t)
    {
        float el = 0f;
        while (el < t)
        {
            el += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(a, b, el / t);
            yield return null;
        }
        canvasGroup.alpha = b;
    }
}
