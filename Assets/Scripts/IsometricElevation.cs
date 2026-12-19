using UnityEngine;

public class IsometricElevation : MonoBehaviour
{
    [Header("Elevation Settings")]
    [Tooltip("Match this to your Grid's Z Cell Size (usually 1)")]
    public float zStepPerLevel = 1f;

    public void SetElevation(int levelIndex, string physicsLayerName, float newOffset)
    {
        // 1. Switch physics layer to collide with the new floor's walls
        int layer = LayerMask.NameToLayer(physicsLayerName);
        if (layer != -1)
        {
            gameObject.layer = layer;
        }

        // 2. Update Z-position so URP Custom Axis sorting renders the player on top
        Vector3 pos = transform.position;
        pos.z = levelIndex * zStepPerLevel;
        transform.position = pos;

        //3. Update the Offset so SnowRemover placement aligns with new elevation
        this.TryGetComponent<SnowRemover>(out var snowRemover);
        snowRemover.SetTileOffset(newOffset);
    }
}
