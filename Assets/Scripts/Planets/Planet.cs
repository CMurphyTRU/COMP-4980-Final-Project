using UnityEngine;


public class Planet : MonoBehaviour
{
    //Controls the number of vertices along each edge of a cube face. higher values make smoother terrain
    [Range(2, 256)]
    public int resolution = 10;

    [Range(1, 32)]
    public int chunksPerFace = 16;
    
    [Header("Chunk LOD")]
    public Transform playerCamera;
    public bool enableChunkLOD = true;
    public float lodUpdateInterval = 0.25f;
    private float lodTimer;
    public float ultraDetailDistance = 100f;
    public float highDetailDistance = 200f;
    public float mediumDetailDistance = 400f;
    public float lowDetailDistance = 800f;

    [Header("Terrain Collision")]
    public bool enableCollision = true;
    public float collisionDistance = 200f;


    // controls whether or not the planet should be automatically rebuilt when planet settings are changed
    public bool autoUpdate = true;

    // allows a single face to be displayed when inspecting the generated mesh
    public enum FaceRenderMask { All, Top, Bottom, Left, Right, Front, Back }
    public FaceRenderMask faceRenderMask;

    // settings to control terrain elevation and terrain color
    public ShapeSettings shapeSettings;
    public ColorSettings colorSettings;

    // editor foldout code, not related to generation
    [HideInInspector] public bool shapeSettingsFoldout;
    [HideInInspector] public bool colorSettingsFoldout;

    // controls whether or not the planet should be randomly generated each time play mode is entered
    [Header("Random Generation")]
    public bool randomizeSeed = true;
    public int seed = 12345;

    // helper objects for controlling terrain shape and surface colors
    private readonly ShapeGenerator shapeGenerator = new ShapeGenerator();
    private readonly ColorGenerator colorGenerator = new ColorGenerator();

    // Arrays to hold the meshfilters and terrainfaces
    [SerializeField, HideInInspector]
    private MeshFilter[] meshFilters;
    private TerrainFace[] terrainFaces;
    private Transform terrainRoot;

    // builds the planet
    private void Start()
    {
        RandomizeTerrain();

        System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
        GeneratePlanet();
        stopwatch.Stop();

        Debug.Log($"Simplex noise generation time: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");
    }

    private void Update()
    {
        // if lod is disabled or terrain hasnt loaded skip LOD updates
        if (!enableChunkLOD || playerCamera == null)
        {
            return;
        }

        if (terrainFaces == null)
        {
            return;
        }

        // track time since last lod update
        lodTimer += Time.deltaTime;

        if (lodTimer >= lodUpdateInterval)
        {
            lodTimer = 0f;

            UpdateChunkLOD();
        }
    }

    // updates the resolution of each terrain chunk
    void UpdateChunkLOD()
    {
        foreach (TerrainFace chunk in terrainFaces)
        {
            // change the center of the chunk from local coordinates to world coordinates
            Vector3 chunkCenter = transform.TransformPoint(chunk.GetCenter());

            // get distance between player and chunk
            float distance =Vector3.Distance(playerCamera.position, chunkCenter);

            int newResolution;

            //change resolution based on player distance
            if (distance < ultraDetailDistance)
            {
                newResolution = 129;
            }
            else if (distance < highDetailDistance)
            {
                newResolution = 65;
            }
            else if (distance < mediumDetailDistance)
            {
                newResolution = 33;
            }
            else if (distance < lowDetailDistance)
            {
                newResolution = 17;
            }
            else
            {
                newResolution = 9;
            }

            // determine if the chunjk needs a collider based on distance
            bool needsCollider = enableCollision && distance < collisionDistance;

            // if it doesnt, disable collider, and vice versa
            if (!needsCollider)
            {
                chunk.SetCollider(false);
            }

            chunk.SetResolution(newResolution);

            if (needsCollider)
            {
                chunk.SetCollider(true);
            }
        }
    }

    // remove previously generated terrain and divides the six cube faces into chunks
    void Initialize()
    {
        shapeGenerator.UpdateSettings(shapeSettings);
        colorGenerator.UpdateSettings(colorSettings);

        // check if terrain already exists
        if (terrainRoot == null)
        {
            terrainRoot = transform.Find("Terrain");
        }

        // Remove previously generated terrain.
        if (terrainRoot != null)
        {
            MeshFilter[] oldFilters = terrainRoot.GetComponentsInChildren<MeshFilter>();

            // delete old meshes
            foreach (MeshFilter filter in oldFilters)
            {
                if (Application.isPlaying)
                {
                    Destroy(filter.sharedMesh);
                }
                else
                {
                    DestroyImmediate(filter.sharedMesh);
                }
            }

            terrainRoot.gameObject.SetActive(false);

            if (Application.isPlaying)
            {
                Destroy(terrainRoot.gameObject);
            }
            else
            {
                DestroyImmediate(terrainRoot.gameObject);
            }
                
        }

        // Create a parent for all terrain chunks.
        GameObject root = new GameObject("Terrain");

        terrainRoot = root.transform;
        terrainRoot.SetParent(transform, false);

        // calculate total number of chunks
        int totalChunks = 6 * chunksPerFace * chunksPerFace;

        meshFilters = new MeshFilter[totalChunks];
        terrainFaces = new TerrainFace[totalChunks];

        Vector3[] directions =
        {
            Vector3.up,
            Vector3.down,
            Vector3.left,
            Vector3.right,
            Vector3.forward,
            Vector3.back
        };

        string[] faceNames =
        {
            "Top", "Bottom", "Left",
            "Right", "Front", "Back"
        };

        float chunkSize = 1f / chunksPerFace;

        int index = 0;

        // Loop through the six cube faces.
        for (int face = 0; face < 6; face++)
        {
            GameObject faceObject =
                new GameObject(faceNames[face]);

            faceObject.transform.SetParent(
                terrainRoot, false
            );

            // Create a grid of chunks on each face.
            for (int y = 0; y < chunksPerFace; y++)
            {
                for (int x = 0; x < chunksPerFace; x++)
                {
                    GameObject chunkObject = new GameObject($"Chunk {x}, {y}");

                    chunkObject.transform.SetParent(faceObject.transform, false);

                    // assign a mesh renderer and the planets material to each chunk
                    MeshRenderer renderer = chunkObject.AddComponent<MeshRenderer>();

                    renderer.sharedMaterial = colorSettings.planetMaterial;

                    MeshFilter filter = chunkObject.AddComponent<MeshFilter>();

                    filter.sharedMesh = new Mesh();

                    MeshCollider collider = chunkObject.AddComponent<MeshCollider>();

                    collider.enabled = false;

                    meshFilters[index] = filter;

                    // determine position of each chunk within the face
                    Vector2 offset = new Vector2(x * chunkSize, y * chunkSize);

                    terrainFaces[index] = new TerrainFace(shapeGenerator,filter.sharedMesh,resolution,directions[face],offset,chunkSize,collider);

                    index++;
                }
            }

            bool renderFace = faceRenderMask == FaceRenderMask.All || (int)faceRenderMask - 1 == face;

            faceObject.SetActive(renderFace);
        }
    }


    // builds or rebuilds the planet geometry and updates its material colors
    public void GeneratePlanet()
    {
        Initialize();
        GenerateMesh();
        GenerateColors();
    }

    // if auto update is enabled, rebuilds the terrain when the shape settings are changed
    public void OnShapeSettingsUpdated()
    {
        if (autoUpdate)
        {
            Initialize();
            GenerateMesh();
        }
    }

    // if auto update is enabled, refreshes the material colors.
    public void OnColorSettingsUpdated()
    {
        if (autoUpdate)
        {
            Initialize();
            GenerateColors();
        }
    }

    // constructs the face meshes and passes the bounds of the elevations to the color generator
    void GenerateMesh()
    {
        for (int i = 0; i < terrainFaces.Length; i++)
        {
            terrainFaces[i].ConstructMesh();
        }

        colorGenerator.UpdateElevation(
            shapeGenerator.ElevationMinMax
        );
    }

    // builds the gradient used by the planet material
    private void GenerateColors()
    {
        colorGenerator.UpdateColors();
    }

    // sets either a random or a fixed seed assigned each noise layer a 3d sampling offset
    private void RandomizeTerrain()
    {
        if (randomizeSeed)
        {
            seed = System.Environment.TickCount;
        }

        // call unity's random generator so the offsets cand be reproduced
        Random.InitState(seed);

        foreach (ShapeSettings.NoiseLayer layer in shapeSettings.noiseLayers)
        {
            layer.noiseSettings.simpleNoiseSettings.centre = new Vector3(
                Random.Range(-10000f, 10000f),
                Random.Range(-10000f, 10000f),
                Random.Range(-10000f, 10000f));
        }
    }
}
