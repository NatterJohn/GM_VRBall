using System;
using UnityEngine;

public class PlanePhysics : MonoBehaviour, IPhysical
{
    public int Rank => 0;

    internal Vector3 normal { get => transform.up; }

    #region Collision Detection
    public bool isColliding(IPhysical b)
    {
       if (b is PlanePhysics)
       {
            return false;
       }
       if (b is SpherePhysics sphere) 
       { 
            return isSphereColliding(sphere);
       }
       return false;
    }

    public bool isSphereColliding(SpherePhysics sphere)
    {
        Vector3 v = sphere.transform.position - transform.position;
        Vector3 p = Utils.parallelTo(v, normal);
        return p.magnitude < sphere.radius;
    }
    #endregion

    public void resolveCollision(IPhysical b, ref Vector3 velocityOut, ref Vector3 transformOut) { }

    public void afterCollision(Vector3 positionOut, Vector3 velocity) { }
}
