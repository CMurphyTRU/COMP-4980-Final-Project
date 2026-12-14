using UnityEngine;
using System.Collections.Generic;

internal sealed class TerrainFace
{
    ShapeGenerator shapeGenerator;
    Mesh mesh;
    int resolution;

    Vector3 localUp;
    Vector3 axisA;
    Vector3 axisB;

    Vector2 offset;
    float size;

    

    MeshCollider meshCollider;

    // terrain chunk constructor
    public TerrainFace(ShapeGenerator shapeGenerator,Mesh mesh,int resolution,Vector3 localUp,Vector2 offset,float size, MeshCollider meshCollider)
    {
        this.shapeGenerator = shapeGenerator;
        this.mesh = mesh;
        this.resolution = resolution;
        this.localUp = localUp;

        this.offset = offset;
        this.size = size;

        this.meshCollider = meshCollider;

        axisA = new Vector3(localUp.y, localUp.z, localUp.x);

        axisB = Vector3.Cross(localUp, axisA);
    }
    
    // generate vertices and triangles to make terrain chunk
    public void ConstructMesh()
    {
        Vector3[] vertices = new Vector3[resolution * resolution];

        int[] triangles = new int[(resolution - 1) * (resolution - 1) * 6];

        int triIndex = 0;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int i = x + y * resolution;

                // position of the vertex within the chunk
                Vector2 percent = new Vector2(x, y) / (resolution - 1);

                // location of the position within the entire face
                percent = offset + percent * size;

                // convert that position into a position on the entire sphere
                Vector3 pointOnUnitCube = localUp + (percent.x - 0.5f) * 2f * axisA + (percent.y - 0.5f) * 2f * axisB;

                Vector3 pointOnUnitSphere = pointOnUnitCube.normalized;

                vertices[i] = shapeGenerator.CalculatePointOnPlanet(pointOnUnitSphere);

                // two triangles for each square in the grid
                if (x != resolution - 1 &&y != resolution - 1)
                {
                    triangles[triIndex] = i;
                    triangles[triIndex + 1] = i + resolution + 1;
                    triangles[triIndex + 2] = i + resolution;

                    triangles[triIndex + 3] = i;
                    triangles[triIndex + 4] = i + 1;
                    triangles[triIndex + 5] = i + resolution + 1;

                    triIndex += 6;
                }
            }
        }

        if (meshCollider.enabled)
        {
            meshCollider.sharedMesh = null;
        }

        mesh.Clear();

        // use larger indicies if the mesh has more vertices than 16 bit can support
        if (vertices.Length > 65535)
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }
        else
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt16;
        }


        mesh.vertices = vertices;
        mesh.triangles = triangles;

        // fix lighting
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        if (meshCollider.enabled)
        {
            meshCollider.sharedMesh = mesh;
        }
    }

    public int GetResolution()
    {
        return resolution;
    }

    // get center position of the chunk on the surface of the planet
    public Vector3 GetCenter()
    {
        Vector2 percent = offset + Vector2.one * size * 0.5f;

        Vector3 pointOnUnitCube = localUp + (percent.x - 0.5f) * 2f * axisA + (percent.y - 0.5f) * 2f * axisB;

        return shapeGenerator.CalculatePointOnPlanet(pointOnUnitCube.normalized);
    }
    
    public void SetResolution(int newResolution)
    {
        if (resolution == newResolution)
        {
            return;
        }

        resolution = newResolution;

        ConstructMesh();
    }

    public void SetCollider(bool enabled)
    {
        if (meshCollider.enabled == enabled)
        {
            return;
        }

        if (enabled)
        {
            meshCollider.sharedMesh = mesh;
            meshCollider.enabled = true;
        }
        else
        {
            meshCollider.enabled = false;
            meshCollider.sharedMesh = null;
        }
    }
}
