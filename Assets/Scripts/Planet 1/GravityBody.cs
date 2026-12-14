using UnityEngine;

public class GravityBody : MonoBehaviour
{

    public PlanetGravity planetGravity;

    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (planetGravity != null)
        {
            planetGravity.Attract(rb);
        }   
    }
}
