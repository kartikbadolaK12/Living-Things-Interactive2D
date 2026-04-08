using UnityEngine;

public class RotateLoop : MonoBehaviour
{
    public enum RotateAxis
    {
        X,
        Y,
        Z
    }

    [Header("Rotation Settings")]
    public RotateAxis axis = RotateAxis.Z;
    public float rotationSpeed = 100f; // degrees per second

    void Update()
    {
        float speed = rotationSpeed * Time.deltaTime;

        switch (axis)
        {
            case RotateAxis.X:
                transform.Rotate(speed, 0f, 0f);
                break;

            case RotateAxis.Y:
                transform.Rotate(0f, speed, 0f);
                break;

            case RotateAxis.Z:
                transform.Rotate(0f, 0f, speed);
                break;
        }
    }
}
