using UnityEngine;

public static class Utils
{
    public static Vector3 parallelTo(Vector3 v, Vector3 n)
    {
        Vector3 n_normal = n.normalized;
        return Vector3.Dot(v, n_normal) * n_normal;
    }

    public static Vector3 perependicularTo(Vector3 v, Vector3 n)
    {
        return v - parallelTo(v, n);
    }

    public static float distanceToPlane(Vector3 point, PlanePhysics plane)
    {
        Vector3 v = point - plane.transform.position;
        return Vector3.Dot(v, plane.normal);
    }
}
