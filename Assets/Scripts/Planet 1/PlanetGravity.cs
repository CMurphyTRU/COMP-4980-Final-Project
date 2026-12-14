using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    public float gravity = 9.81f;

    public void Attract(Rigidbody body)
    {
        Vector3 gravityDirection = (transform.position - body.position).normalized;

        body.AddForce(gravityDirection * gravity, ForceMode.Acceleration);
    }
}
