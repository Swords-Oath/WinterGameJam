using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CheckToadMission : MonoBehaviour
{
    
    [SerializeField] List<GameObject> hats = new List<GameObject>();

    [SerializeField] GameObject idleToad;
    [SerializeField] GameObject activeToad;
    public NPC1 npc1;

    [Header("UI Assets")]
    [SerializeField] Image penguinCheck;

    private void Start()
    {
        string penguinCheck = PlayerPrefs.GetString("Penguin", "false");
        if(penguinCheck == "true")
            ChangeMissionState();
    }

    public void CheckMissionState()
    {
        /*int hatCount = 0;
        for (int i = 0; i < hats.Count; i++)
        {
            if(!hats[i].activeSelf)
                hatCount++;
        }

        if(hatCount == 4)
        {
            ChangeMissionState();
        }*/

        
    }

    private void Update()
    {
        if (npc1.isDone)
        {
            FinishMissionState();
        }
    }

    public void ChangeMissionState()
    {
        //idlePenguin.SetActive(false);
        //activePenguin.SetActive(true);
        //penguinCheck.gameObject.SetActive(true);

        //PlayerPrefs.SetString("Penguin", "true");
    }

    private void FinishMissionState()
    {
        idleToad.SetActive(false);
        activeToad.SetActive(true);
    }
}
