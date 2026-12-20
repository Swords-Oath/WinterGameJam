using UnityEngine;

public class PauseController : MonoBehaviour
{
    private void Start()
    {
        PauseController.SetPause(false);
    }

    public static bool IsGamePaused { get; private set; } = false;

    public static void SetPause(bool pause)
    {
        IsGamePaused = pause;
    }
}
