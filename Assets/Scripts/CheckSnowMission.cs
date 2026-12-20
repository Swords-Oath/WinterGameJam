using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CheckSnowMission : MonoBehaviour
{
    
    [SerializeField] List<GameObject> snowman = new List<GameObject>();

    [SerializeField] GameObject idleSnowman;
    [SerializeField] GameObject activeSnowman;
    [SerializeField] GameObject thirdSnowman;
    public NPC1 npc1;

    public void CheckMissionState()
    {
        int snowmanCount = 0;
        for (int i = 0; i < snowman.Count; i++)
        {
            if(snowman[i].transform.GetChild(0).gameObject.activeSelf)
                snowmanCount++;
        }

        if(snowmanCount == 4)
        {
            ChangeMissionState();
        }

        
    }

    private void Update()
    {
        if (npc1.isDone)
        {
            FinishMissionState();
        }
    }

    private void ChangeMissionState()
    {
        idleSnowman.SetActive(false);
        activeSnowman.SetActive(true);
    }

    private void FinishMissionState()
    {
        activeSnowman.SetActive(false);
        thirdSnowman.SetActive(true);
    }
}
