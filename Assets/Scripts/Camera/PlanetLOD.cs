using UnityEngine;

public class PlanetLOD : MonoBehaviour
{
    public Planet planet;
    public Transform camera;

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(camera.position, planet.transform.position);

        float radius = planet.shapeSettings.planetRadius;

        float altitude = distance - radius;

        int newResolution;

        if (altitude > radius * 5f)
        {
            newResolution = 32;
        }
        else if (altitude > radius * 2f)
        {
            newResolution = 32;
        }
        else if (altitude > radius)
        {
            newResolution = 64;
        }
        else if (altitude > radius * 0.25f)
        {
            newResolution = 128;
        }
        else
        {
            newResolution = 256;
        }

        if (planet.resolution != newResolution)
        {
            planet.resolution = newResolution;
            planet.GeneratePlanet();
        }
    }
}
