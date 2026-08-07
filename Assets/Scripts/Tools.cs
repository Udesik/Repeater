using UnityEngine;

public static class Tools
{
    public static Vector3 GetRandomPosition(Vector3 point1, Vector3 point2)
    {
        return new Vector3(Random.Range(point1.x, point2.x), Random.Range(point1.y, point2.y), 0);
    }
}
