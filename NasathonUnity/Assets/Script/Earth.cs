using UnityEngine;

public class Earth : MeshGenerator
{
    [SerializeField] private Ocean ocean;
    [SerializeField] private Mantle mantle;

    Vector3 lastHitPoint;

    void Awake()
    {
        ocean = GameObject.Find("Ocean").GetComponent<Ocean>();
        mantle = GameObject.Find("Mantle").GetComponent<Mantle>();
    }

    public void CrumpleAtWorldPoint(Vector3 worldImpactPoint, AsteroidImpactData data)
    {
        lastHitPoint = worldImpactPoint;

        MeshFilter mf = GetComponent<MeshFilter>();
        Mesh mesh = mf.sharedMesh;
        Vector3[] vertices = mesh.vertices;

        double radius = (data.impact_crater.crater_radius_km * 100000.0) / GameBackend.Instance.scaleFactor;

        Debug.Log($"CrumpleAtWorldPoint at {worldImpactPoint} with radius {radius}m");  

        // Convert world point into *local space of the mesh*
        Vector3 localImpactPoint = transform.InverseTransformPoint(worldImpactPoint);

        for (int i = 0; i < vertices.Length; i++)
        {
            // vertices[i] is already in local space
            float dist = Vector3.Distance(vertices[i], localImpactPoint);

            if (dist < radius)
            {
                double falloff = 1.0f - (dist / radius * 2.0f);
                double push = falloff * radius;

                // Push vertex inward toward center of sphere (or toward impact point if desired)
                vertices[i] -= vertices[i].normalized * (float) push * 2f;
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

        mantle.CrumpleAtWorldPoint(worldImpactPoint, data);
        ocean.StartTsunami(worldImpactPoint, data);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateIcosphere();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Raycast Hit Point (world): " + hit.point);
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red, 2f);

                lastHitPoint = hit.point;  // For OnDrawGizmos
                //CrumpleAtWorldPoint(hit.point, crumpleRadius, crumpleAmount, 1.0f);
            }
            else
            {
                Debug.LogWarning("Raycast did not hit anything.");
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(lastHitPoint, 0.05f);
    }
}