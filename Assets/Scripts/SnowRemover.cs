using UnityEngine;
using UnityEngine.Tilemaps;

public class SnowRemover : MonoBehaviour
{
    [SerializeField] public Tile snowTile;

    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private PlayerAnimator playerAnim;

    // Remove a tile at Player Position
    public void RemoveSnowTile()
    {
        Vector3Int playerCell = targetTilemap.WorldToCell(transform.position);
        Vector3Int cellInFront = playerCell + GetFacingDirection();

        Vector3 targetWorld = targetTilemap.GetCellCenterWorld(cellInFront);
        Debug.DrawLine(transform.position, targetWorld, Color.red, 3f);
        Debug.Log($"PlayerPos: {transform.position} | PlayerCell: {playerCell} | Facing: {GetFacingDirection()} | TargetCell: {cellInFront} | TargetWorld: {targetWorld}");

        if (targetTilemap.HasTile(cellInFront))
        {
            targetTilemap.SetTile(cellInFront, null);
        }

    }

    public void AddSnowTile()
    {
        Vector3Int playerCell = targetTilemap.WorldToCell(transform.position);
        Vector3Int cellInFront = playerCell + GetFacingDirection();

        Vector3 targetWorld = targetTilemap.GetCellCenterWorld(cellInFront);
        Debug.DrawLine(transform.position, targetWorld, Color.red, 3f);
        Debug.Log($"PlayerPos: {transform.position} | PlayerCell: {playerCell} | Facing: {GetFacingDirection()} | TargetCell: {cellInFront} | TargetWorld: {targetWorld}");

        if (!targetTilemap.HasTile(cellInFront))
        {
            targetTilemap.SetTile(cellInFront, snowTile);
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(0, 0.1f, 0), Quaternion.identity, Vector3.one);
            targetTilemap.SetTransformMatrix(cellInFront, matrix);
        }

    }

    public Vector3Int GetTilePositionInFront()
    {
        Vector3 flatWorldPos = new Vector3(transform.position.x, transform.position.y, 0f);
        // Convert Player world coordinates to the isometric grid's cell coordinates
        Vector3Int playerCell = targetTilemap.WorldToCell(flatWorldPos + GetFacingDirection());


        Vector3Int targetCell = playerCell + GetFacingDirection();
        return targetCell;
    }

    public Vector3Int GetFacingDirection()
    {
        string facingDir = playerAnim.PlayerFacingDirection();
        if (facingDir == null) facingDir = "Up";

        Vector3Int offset = Vector3Int.zero;
        switch (facingDir)
        {
            case "Up":
                offset = new Vector3Int(-1, 0, 0);
                break;
            case "Left":
                offset = new Vector3Int(0, -1, 0);
                break;
            case "Right":
                offset = new Vector3Int(0, 1, 0);
                break;
            case "Down":
                offset = new Vector3Int(1, 0, 0);
                break;
        }

        return offset;
    }
}
