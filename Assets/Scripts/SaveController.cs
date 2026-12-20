using Microsoft.Unity.VisualStudio.Editor;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private string snowmanMissionState;

    private CheckSnowMission snowmanMissionManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Define save location
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");

        LoadGame();
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            //playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            playerControllerPosition = GameObject.FindGameObjectWithTag("PlayerController").transform.position
        }; 

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            //GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            GameObject.FindGameObjectWithTag("PlayerController").transform.position = saveData.playerControllerPosition;
        }
        else
        {
            SaveGame();
        }
    }

    public void StartGame(string newSceneName)
    {
        SceneManager.LoadScene(newSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void EndGameQuit()
    {
        PlayerPrefs.SetString("Snowman", "false");
        PlayerPrefs.SetString("Penguin", "false");
        PlayerPrefs.SetString("Toad", "false");

        Application.Quit();
    }
}
