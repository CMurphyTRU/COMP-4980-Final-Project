using UnityEngine;
using UnityEngine.InputSystem;

public class ShipTeleport : MonoBehaviour
{
    public GameObject player;
    public GameObject spaceship;

    public Camera playerCamera;
    public Camera shipCamera;

    public ShipController shipController;
    public Planet[] planets;

    public float teleportDistance = 150f;
    public float spawnHeight = 2f;

    public GameObject teleportToPlanetText;
    public GameObject teleportToShipText;

    private bool inShip = true;


    // game starts with player in spaceship
    void Start()
    {
        player.SetActive(false);
        shipCamera.gameObject.SetActive(true);
        shipController.enabled = true;

        UpdateLODCamera(shipCamera.transform);
    }

    void Update()
    {
        // press F key to teleport to planet when close enough
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (inShip)
            {
                TeleportToPlanet();
            }
            else
            {
                TeleportToShip();
            }
        }

        UpdateUI();
    }

    // teleport player to planet if close enough
    void TeleportToPlanet()
    {
        Planet closestPlanet = FindClosestPlanet();

        if (closestPlanet == null)
        {
            return;
        }
            
        // direction from spaceship to the planets center
        Vector3 direction = (closestPlanet.transform.position - spaceship.transform.position).normalized;

        RaycastHit hit;
        
        // find nearby terrain to teleport player to, and ensure the terrain belongs to the closest planet
        if (Physics.Raycast(spaceship.transform.position, direction, out hit, teleportDistance))
        {
            if (!hit.transform.IsChildOf(closestPlanet.transform))
            {
                return;
            }
                
            // correctly align the player relative to the planet, disable the ship controls, and enable the player controls
            Vector3 planetUp = (hit.point - closestPlanet.transform.position).normalized;

            player.transform.position = hit.point + planetUp * spawnHeight;

            player.transform.rotation = Quaternion.FromToRotation(player.transform.up, planetUp) * player.transform.rotation;

            shipController.enabled = false;

            shipCamera.gameObject.SetActive(false);
            player.SetActive(true);
            playerCamera.gameObject.SetActive(true);

            UpdateLODCamera(playerCamera.transform);

            inShip = false;
        }
    }

    // disable player controls and enable ship controls and camera
    void TeleportToShip()
    {
        player.SetActive(false);

        shipCamera.gameObject.SetActive(true);
        shipController.enabled = true;

        UpdateLODCamera(shipCamera.transform);

        inShip = true;
    }

    // find the closest planet to the player
    Planet FindClosestPlanet()
    {
        Planet closestPlanet = null;
        float closestDistance = float.MaxValue;

        foreach (Planet planet in planets)
        {
            if (planet == null)
            {
                continue;
            }
                

            float distance = Vector3.Distance(spaceship.transform.position, planet.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlanet = planet;
            }
        }

        return closestPlanet;
    }

    // when the player switches from ship to player or vice versa, update the camera that is used to determine the distance from the terrain for LOD calculation purposes
    void UpdateLODCamera(Transform activeCamera)
    {
        foreach (Planet planet in planets)
        {
            if (planet != null)
            {
                planet.playerCamera = activeCamera;
            }
        }
    }

    // only allow the player to teleport if they are close enough to the planet
    bool CanTeleport()
    {
        Planet closestPlanet = FindClosestPlanet();

        if (closestPlanet == null)
            return false;

        Vector3 direction = (closestPlanet.transform.position -spaceship.transform.position).normalized;

        RaycastHit hit;

        if (Physics.Raycast(spaceship.transform.position, direction, out hit, teleportDistance))
        {
            return hit.transform.IsChildOf(closestPlanet.transform);
        }

        return false;
    }
    
    // enable small on screen text when player is near enough to a planet and disable it when player moves too far away
    void UpdateUI()
    {
        if (inShip)
        {
            teleportToPlanetText.SetActive(CanTeleport());
            teleportToShipText.SetActive(false);
        }
        else
        {
            teleportToPlanetText.SetActive(false);
            teleportToShipText.SetActive(true);
        }
    }
}