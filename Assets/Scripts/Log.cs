using UnityEngine;

public class Log : MonoBehaviour
{
    public float RotationSpeed;

    private void Update()
    {
        transform.Rotate(new Vector3(0, 0, RotationSpeed * Time.deltaTime));
    }
}
