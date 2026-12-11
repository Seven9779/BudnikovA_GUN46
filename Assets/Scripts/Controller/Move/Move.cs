using UnityEngine;

public struct Move
{
    public readonly Vector2Int From;
    public readonly Vector2Int To;
    
    public Move(Vector2Int from, Vector2Int to)
    {
        From = from;
        To = to;
    }
}