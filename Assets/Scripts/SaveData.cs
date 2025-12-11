using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public string mapBoundary; //the boundary name for the map
    public List<InventorySaveData> inventorySaveData;
    public List<QuestProgress> questProgressData;
    public List<string> handinQuestIDs;
}

public class ChestSaveData
{
    public string chesID;
    public bool isOpened;
}
