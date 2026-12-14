using UnityEngine;

public class Ocean : MonoBehaviour
{
    public ShapeSettings shapeSettings;

    // size of the ocean sphere
    [Range(0f, 0.3f)]
    public float seaLevel = 0.03f;
    

    // Update is called once per frame
    void Update()
    {
        // get the radius of the planet, calculate the radius of the ocean sphere, and apply the transform
        float radius = shapeSettings.planetRadius;

        float oceanRadius = radius * (1f + seaLevel);

        transform.localScale = Vector3.one * oceanRadius * 2f;
    }
}
