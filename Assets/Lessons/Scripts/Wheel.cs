
using UnityEngine;

public class Wheel : MonoBehaviour
{
    public bool canSteer;
    public WheelCollider collider;
    public Transform render;

    private void Update()
    {
        if (canSteer)
        {
            render.localEulerAngles = new Vector3(render.localEulerAngles.x,
                collider.steerAngle - render.localEulerAngles.z, render.localEulerAngles.z);
        }
        
        render.Rotate(collider.rpm / 60 * 360 * Time.deltaTime, 0, 0);
    }
}
