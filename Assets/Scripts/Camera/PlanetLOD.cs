using UnityEngine;

public class PlanetLOD : MonoBehaviour
{
    public Planet planet;
    public Transform camera;

    // Update is called once per frame
    void Update()
    {
        // Calculate the distance between the camera and the center of the planet
        float distance = Vector3.Distance(camera.position, planet.transform.position);

        // get the radius of the planet
        float radius = planet.shapeSettings.planetRadius;

        // figure out how far the camera is from the surface of the planet
        float altitude = distance - radius;

        int newResolution;

        // calculate the resolution of the planet based on how far away the camera is
        if (altitude > radius * 5f)
        {
            newResolution = 16;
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

        // only need to regenerate the planet if something changes
        if (planet.resolution != newResolution)
        {
            planet.resolution = newResolution;
            planet.GeneratePlanet();
        }
    }
}
