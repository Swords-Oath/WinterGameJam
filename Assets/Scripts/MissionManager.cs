using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    [SerializeField] List<GameObject> checks = new List<GameObject>();

    public void CheckGameStatus()
    {
        int checkCount = 0;
        for (int i = 0; i < checks.Count; i++)
        {
            if (checks[i].activeSelf)
            {
                checkCount++;
            }
        }

        if (checkCount == 3)
            SceneManager.LoadScene("EndScene");
    }
}
