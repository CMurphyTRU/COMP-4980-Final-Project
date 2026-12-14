using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    public float gravity = 9.81f;
    
    public void Attract(Rigidbody body)
    {
        // calculate the direction from the player to the center of the planet
        Vector3 gravityDirection = (transform.position - body.position).normalized;

        // pull player towards planet center
        body.AddForce(gravityDirection * gravity, ForceMode.Acceleration);
    }
}
