using System;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class SpherePhysics : MonoBehaviour, IPhysical
{
    public Vector3 acceleration, velocity, v0, p0;
    public float gravity = 9.81f, CoR = 0.5f, mass = 1f;

    public int Rank => 1;

    internal float radius { get => transform.localScale.x * 0.5f; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        acceleration = gravity * Vector3.down;
    }

    // Update is called once per frame
    void Update()
    {
        v0 = velocity;
        p0 = transform.position;

        velocity += acceleration * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
    }

    #region Collision Detection
    public bool isColliding(IPhysical b)
    {
        if (b is PlanePhysics plane)
        {
            return plane.isSphereColliding(this);
        }
        if (b is SpherePhysics sphere)
        {
            return isSphereColliding(sphere);
            //Vector3 v = sphere.transform.position - this.transform.position;
            //return v.magnitude < (sphere.radius + this.radius);
        }
        return false;
    }

    bool isSphereColliding(SpherePhysics b)
    {
        Vector3 v = b.transform.position - transform.position;
        return v.magnitude < (radius + b.radius);
    }
    #endregion

    #region Collision Resolution
    public void resolveCollision(IPhysical other, ref Vector3 velOut, ref Vector3 posOut)
    {
        float dt = Time.deltaTime;
        if (other is PlanePhysics plane)
        {
            ResolvePlaneCollision(plane, dt);
        }
        if (other is SpherePhysics sphere)
        {
            ResolveSphereCollision(sphere, ref velOut, ref posOut, dt);
        }
    }

    void ResolvePlaneCollision(PlanePhysics plane, float dt)
    {
        float ToI = TimeOfImpact(plane, p0, dt);

        Vector3 velToI = v0 + acceleration * ToI;
        Vector3 posToI = p0 + velToI * ToI;
        Vector3 velParallel = Utils.parallelTo(velToI, plane.normal);
        Vector3 velPerp = Utils.perependicularTo(velToI, plane.normal);
        Vector3 velAfter = -CoR * velParallel + velPerp;

        float remainingTime = dt - ToI;

        velocity = velAfter + acceleration * remainingTime;
        transform.position = posToI + velocity * remainingTime;

        if (plane.isSphereColliding(this))
        {
            float d = Utils.distanceToPlane(transform.position, plane) - radius;
            transform.position -= d * plane.normal;
            velocity = Utils.perependicularTo(velocity, plane.normal);
        }

        //transform.position -= velocity * dt;
        //Vector3 velParallel = Utils.parallelTo(velocity, plane.normal);
        //Vector3 velPerp = Utils.perependicularTo(velocity, plane.normal);
        //velocity = velPerp - (r * velParallel);
    }

    void ResolveSphereCollision(SpherePhysics b, ref Vector3 velOut, ref Vector3 posOut, float dt)
    {
        float ToI = TimeOfImpact(b, p0, dt);

        Vector3 aVelToI = v0 + acceleration * ToI;
        Vector3 aPosToI = p0 + aVelToI * ToI;

        Vector3 bVelToI = b.v0 + b.acceleration * ToI;
        Vector3 bPosToI = b.p0 + bVelToI * ToI;

        Vector3 normal = (aPosToI - bPosToI).normalized;

        Vector3 aVelParallel = Utils.parallelTo(aVelToI, normal);
        Vector3 bVelParallel = Utils.parallelTo(bVelToI, normal);

        Vector3 aVelPerpAfter = ElasticCollision(aVelParallel, bVelParallel, mass, b.mass);
        Vector3 bVelPerpAfter = ElasticCollision(bVelParallel, aVelParallel, b.mass, mass);

        Vector3 aVelAfter = -CoR * aVelParallel + aVelPerpAfter;
        Vector3 bVelAfter = -CoR * bVelParallel + bVelPerpAfter;

        float remainingTime = dt - ToI;
        velocity = aVelAfter + acceleration * remainingTime;
        transform.position = aPosToI + velocity * remainingTime;

        velOut = bVelAfter + b.acceleration * remainingTime;
        posOut = bPosToI + velOut * remainingTime;
    }

    private float TimeOfImpact(IPhysical obj, Vector3 p0, float dt)
    {
        float d0, d1, speed, ToI = 0;
        if (obj is PlanePhysics plane)
        {
            d0 = Utils.distanceToPlane(p0, plane) - radius;
            d1 = Utils.distanceToPlane(transform.position, plane) - radius;
            speed = (d1 - d0) / dt;
            ToI = -d0 / speed;
        }
        if (obj is SpherePhysics sphere)
        {
            d0 = Vector3.Distance(p0, sphere.p0) - radius - sphere.radius;
            d1 = Vector3.Distance(transform.position, sphere.transform.position) - radius - sphere.radius;
            speed = (d1 - d0) / dt;
            ToI = -d0 / speed;
        }
        return ToI;
    }

    private Vector3 ElasticCollision(Vector3 vA, Vector3 vB, float mA, float mB)
    {
        float calc1 = ((mA - mB) / (mA + mB));
        Vector3 x = calc1 * vA;
        float calc2 = ((2 * mB) / (mA + mB));
        Vector3 y = calc2 * vB;

        return x + y;
    }
    #endregion

    #region After Collision
    public void afterCollision(Vector3 vel, Vector3 pos)
    {
        velocity = vel;
        transform.position = pos;
    }
    #endregion
}
