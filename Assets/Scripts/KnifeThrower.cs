using UnityEngine;

public class KnifeThrower : MonoBehaviour
{
    public float ThrowForce;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) )
        {
            _rigidbody.linearVelocity = Vector2.up * ThrowForce;
            
        }
    }
}
