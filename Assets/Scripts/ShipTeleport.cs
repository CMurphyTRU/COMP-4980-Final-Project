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

    void Start()
    {
        player.SetActive(false);
        shipCamera.gameObject.SetActive(true);
        shipController.enabled = true;

        UpdateLODCamera(shipCamera.transform);
    }

    void Update()
    {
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

    void TeleportToPlanet()
    {
        Planet closestPlanet = FindClosestPlanet();

        if (closestPlanet == null)
            return;

        Vector3 direction = (
            closestPlanet.transform.position -
            spaceship.transform.position
        ).normalized;

        RaycastHit hit;

        if (Physics.Raycast(
            spaceship.transform.position,
            direction,
            out hit,
            teleportDistance))
        {
            if (!hit.transform.IsChildOf(
                closestPlanet.transform))
                return;

            Vector3 planetUp = (
                hit.point - closestPlanet.transform.position
            ).normalized;

            player.transform.position =
                hit.point + planetUp * spawnHeight;

            player.transform.rotation =
                Quaternion.FromToRotation(
                    player.transform.up, planetUp
                ) * player.transform.rotation;

            shipController.enabled = false;

            shipCamera.gameObject.SetActive(false);
            player.SetActive(true);
            playerCamera.gameObject.SetActive(true);

            UpdateLODCamera(playerCamera.transform);

            inShip = false;
        }
    }

    void TeleportToShip()
    {
        player.SetActive(false);

        shipCamera.gameObject.SetActive(true);
        shipController.enabled = true;

        UpdateLODCamera(shipCamera.transform);

        inShip = true;
    }

    Planet FindClosestPlanet()
    {
        Planet closestPlanet = null;
        float closestDistance = float.MaxValue;

        foreach (Planet planet in planets)
        {
            if (planet == null)
                continue;

            float distance = Vector3.Distance(
                spaceship.transform.position,
                planet.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlanet = planet;
            }
        }

        return closestPlanet;
    }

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

    bool CanTeleport()
    {
        Planet closestPlanet = FindClosestPlanet();

        if (closestPlanet == null)
            return false;

        Vector3 direction = (
            closestPlanet.transform.position -
            spaceship.transform.position
        ).normalized;

        RaycastHit hit;

        if (Physics.Raycast(
            spaceship.transform.position,
            direction,
            out hit,
            teleportDistance))
        {
            return hit.transform.IsChildOf(
                closestPlanet.transform
            );
        }

        return false;
    }
    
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