using UnityEngine;
using UnityEngine.UIElements;

public interface IPhysical
{
    int Rank { get; }

    void afterCollision(Vector3 velocity, Vector3 position);
    bool isColliding(IPhysical b);
    void resolveCollision(IPhysical b, ref Vector3 velocity, ref Vector3 position);
}
