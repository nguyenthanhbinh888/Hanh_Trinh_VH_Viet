using UnityEngine;
using UnityEngine.Video;

public class RitualAltar : MonoBehaviour, IInteractable
{
    [Header("Video sự kiện Hai Bà Trưng")]
    public VideoClip ritualVideo;

    private bool isPlaying = false;

    public bool CanInteract()
    {
        return !isPlaying && !PauseController.IsGamePaused;
    }

    public void Interact()
    {
        Debug.Log("RitualAltar: Player interact.");
        if (!CanInteract()) return;
        if (VideoCutsceneController.Instance == null)
        {
            Debug.LogError("RitualAltar: Không tìm thấy VideoCutsceneController trong scene!");
            return;
        }

        isPlaying = true;

        VideoCutsceneController.Instance.PlayVideo(ritualVideo, () =>
        {
            // Hết video, cho tương tác lại nếu muốn
            isPlaying = false;

            // Nếu bạn muốn sau video thì mới cho NPC hỏi đáp,
            // có thể set 1 biến static hoặc gọi 1 hàm trong NPC ở đây.
        });
    }

}
