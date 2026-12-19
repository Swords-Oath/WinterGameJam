using UnityEngine;

public class RampTrigger : MonoBehaviour
{
    [Tooltip("0 for ground, 1 for first elevation, etc.")]
    public int targetElevationLevel = 1;

    [Tooltip("The Physics Layer the player should switch to (e.g., Player_Level1)")]
    public string targetPlayerLayer = "Player_Level1";

    [Tooltip("The new tile placement offset for placing snow tiles")]
    public float elevationOffset;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IsometricElevation>(out var playerElevation))
        {
            playerElevation.SetElevation(targetElevationLevel, targetPlayerLayer, elevationOffset);
        }
    }
}
