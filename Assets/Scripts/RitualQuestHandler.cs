using System.Collections.Generic;
using UnityEngine;

public class RitualQuestHandler : MonoBehaviour
{
    [Header("Quest liên quan bàn lễ")]
    public string questID;                 // questID của nhiệm vụ thu thập lễ vật

    [Header("Màn đen mô tả ông lão bày lễ")]
    public CutsceneBlackout blackout;      // kéo GameObject có script CutsceneBlackout vào đây
    [TextArea(2, 4)]
    public string[] ritualLines;           // các dòng mô tả hiện trên màn đen

    [Header("Bàn lễ sau khi hoàn thành")]
    public GameObject altarPrefab;         // nếu muốn spawn prefab mới
    public Transform altarSpawnPoint;      // vị trí spawn
    public GameObject altarExisting;       // nếu bạn đã đặt sẵn bàn lễ trong scene, để inactive

    public void PlayRitualCutsceneAndSpawnAltar()
    {
        Debug.Log("RitualQuestHandler: Bắt đầu cutscene bàn lễ.");

        if (blackout == null)
        {
            Debug.LogError("RitualQuestHandler: Chưa gán CutsceneBlackout!");
            SpawnAltar();
            return;
        }

        List<string> lines = new List<string>(ritualLines);
        if (lines.Count == 0)
        {
            lines.Add("Ông lão chậm rãi bày từng lễ vật lên bàn thờ, thắp nén nhang trầm...");
            lines.Add("Không khí trang nghiêm bao trùm, như đưa bạn quay về thời Hai Bà Trưng khởi nghĩa.");
        }

        blackout.PlayLines(lines, SpawnAltar);
    }

    private void SpawnAltar()
    {
        Debug.Log("RitualQuestHandler: Spawn bàn lễ.");

        if (altarPrefab != null && altarSpawnPoint != null)
        {
            Instantiate(altarPrefab, altarSpawnPoint.position, Quaternion.identity);
            return;
        }

        if (altarExisting != null)
        {
            altarExisting.SetActive(true);
        }
    }

}
