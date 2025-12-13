using UnityEngine;
using UnityEngine.XR;

public class GunController : MonoBehaviour
{
    private InputDevice leftController;
    private InputDevice rightController;
    // The ball object
    [SerializeField] public GameObject spherePrefab;
    // The position the balls will be shot from
    [SerializeField] public Transform blaster;
    // Force of the gunshot
    float shootForce = 8f;
    // Cooldown between each shot
    float cooldownTime = 0.5f;
    // Tracks the last time a shot was fired
    private float lastShootTime = -Mathf.Infinity;

    void Start()
    {
        // Set Both contollers
        leftController = GetDevice(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller);
        rightController = GetDevice(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller);
    }

    void Update()
    {
        // Failsafe to reconnect controllers if they get disconnected
        if (!leftController.isValid)
            leftController = GetDevice(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller);
        if (!rightController.isValid)
            rightController = GetDevice(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller);

        // Float to determine the value of the analog input on the trigger
        if (rightController.TryGetFeatureValue(CommonUsages.trigger, out float rightTriggerValue))
        {
            // Gun cannot shoot if the analog input is below 0.1 and the cooldown is still happening
            if (rightTriggerValue > 0.1f && Time.time >= lastShootTime + cooldownTime)
            {
                Shoot(rightTriggerValue);
                // Store the last time a ball was shot to reference for cooldown
                lastShootTime = Time.time;
            }
        }
    }

    void Shoot(float ballSize)
    {
        GameObject sphere = Instantiate(spherePrefab, blaster.position, blaster.rotation);
        SpherePhysics physics = sphere.GetComponent<SpherePhysics>();
        // The larger the input from the trigger, the larger the ball and vice versa 
        sphere.transform.localScale *= (2 * ballSize);
        if (physics != null)
        {
            // The smaller the ball, the more force applied to it and vice versa 
            physics.velocity = blaster.forward * (shootForce / ballSize);
            // Use physics manager so the balls won't spawn without physics
            PhysicsManager manager = FindObjectOfType<PhysicsManager>();
            if (manager != null)
            {
                manager.RegisterObject(physics);
            }
        }
    }

    private InputDevice GetDevice(InputDeviceCharacteristics characteristics)
    {
        // Find appropriate devices
        var devices = new System.Collections.Generic.List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(characteristics, devices);
        return devices.Count > 0 ? devices[0] : default;
    }
}