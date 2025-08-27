using UnityEngine;
using Object = UnityEngine.Object;

public static class PlayerPositionProvider
{
    public static Vector2 Get => Object.FindObjectOfType<Player>().transform.position;
}