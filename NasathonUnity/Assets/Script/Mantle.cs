using UnityEngine;

public class Mantle : MeshGenerator
{
    public Vector3 crumpleCenter = Vector3.up; // Center of the crumple (world or local depending)

    public Vector3[] DeformedVertices { get; private set; }

    public void CrumpleAtWorldPoint(Vector3 worldImpactPoint, AsteroidImpactData data)
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        Mesh mesh = mf.sharedMesh;
        Vector3[] vertices = mesh.vertices;

        // Convert world point into *local space of the mesh*
        Vector3 localImpactPoint = transform.InverseTransformPoint(worldImpactPoint);

        for (int i = 0; i < vertices.Length; i++)
        {
            // vertices[i] is already in local space
            float dist = Vector3.Distance(vertices[i], localImpactPoint);

            if (dist < radius)
            {
                double falloff = 1.0f - (dist / data.impact_crater.crater_radius_km / 12f);
                double push = (falloff / 5.0f) * data.impact_crater.crater_radius_km / 14f;

                // Push vertex inward toward center of sphere (or toward impact point if desired)
                vertices[i] -= vertices[i].normalized * (float) push;
            }
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // ALSO update the collider if using MeshCollider
        var collider = GetComponent<MeshCollider>();
        if (collider != null)
        {
            collider.sharedMesh = null;
            collider.sharedMesh = mesh;
        }

        DeformedVertices = mesh.vertices; 
                
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateIcosphere();
    }

    // Update is called once per frame
    // void Update()
    // {
    //     if (Input.GetMouseButtonDown(0))
    //     {
    //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //         if (Physics.Raycast(ray, out RaycastHit hit))
    //         {
    //             Debug.Log("Raycast Hit Point (world): " + hit.point);
    //             Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red, 2f);

    //             lastHitPoint = hit.point;  // For OnDrawGizmos
    //             CrumpleAtWorldPoint(hit.point);
    //         }
    //         else
    //         {
    //             Debug.LogWarning("Raycast did not hit anything.");
    //         }
    //     }
    // }

    Vector3 lastHitPoint;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(lastHitPoint, 0.05f);
    }
}