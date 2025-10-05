using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(Rigidbody))]
public class Asteroid : MonoBehaviour
{
    public int longitudeSegments = 20;
    public int latitudeSegments = 20;

    private Earth earth;
    private Mesh mesh;

    public AsteroidData data;

    private float diameter;
    private void Start()
    {
        earth = GameObject.Find("Earth").GetComponent<Earth>();
    }

    public async Task InitializeMesh(AsteroidData dataToAssign)
    {
        AsteroidData data = dataToAssign;
        float localScaleFactor = GameBackend.Instance.scaleFactor;
        float radius = data.mean_diameter / 2.0f / localScaleFactor;
        float velocity = data.velocity / localScaleFactor;

        diameter = radius * 2.0f;

        Debug.Log("Radius TEST!!!!: " + radius);
        Debug.Log("Diameter TEST!!!!: " + data.mean_diameter);

        radius = 1.0f;

        Rigidbody rb = GetComponent<Rigidbody>();
        CelestialBody body = GetComponent<CelestialBody>();
        AsteroidImpactData result = await GameBackend.Instance.BigBossSimulation(
            rb.linearVelocity.magnitude / localScaleFactor,
            data.mean_diameter / 2.0f / localScaleFactor,
            90
        );

        if (result != null)
            body.mass = result.asteroid_properties.mass_kg / localScaleFactor;

        mesh = new Mesh();
        mesh.name = "Procedural Asteroid";

        int vertCount = (longitudeSegments + 1) * (latitudeSegments + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector3[] normals = new Vector3[vertCount];
        Vector2[] uv = new Vector2[vertCount];
        int index = 0;

        for (int lat = 0; lat <= latitudeSegments; lat++)
        {
            float a1 = Mathf.PI * lat / latitudeSegments;
            float sin1 = Mathf.Sin(a1);
            float cos1 = Mathf.Cos(a1);

            for (int lon = 0; lon <= longitudeSegments; lon++)
            {
                float a2 = 2 * Mathf.PI * lon / longitudeSegments;
                float sin2 = Mathf.Sin(a2);
                float cos2 = Mathf.Cos(a2);

                float x = sin1 * cos2;
                float y = cos1;
                float z = sin1 * sin2;

                Vector3 vertex = new Vector3(x, y, z) * radius;
                vertices[index] = vertex;
                normals[index] = vertex.normalized;
                uv[index] = new Vector2((float)lon / longitudeSegments, (float)lat / latitudeSegments);
                index++;
            }
        }

        int[] triangles = new int[longitudeSegments * latitudeSegments * 6];
        int triIndex = 0;

        for (int lat = 0; lat < latitudeSegments; lat++)
        {
            for (int lon = 0; lon < longitudeSegments; lon++)
            {
                int current = lat * (longitudeSegments + 1) + lon;
                int next = current + longitudeSegments + 1;

                triangles[triIndex++] = current;
                triangles[triIndex++] = current + 1;
                triangles[triIndex++] = next;

                triangles[triIndex++] = current + 1;
                triangles[triIndex++] = next + 1;
                triangles[triIndex++] = next;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.normals = normals;
        mesh.uv = uv;

        //ApplyCraters(vertices, radius, craterCount: 3);

        //mesh.vertices = vertices;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;

        // ALSO update the collider if using MeshCollider
        var collider = GetComponent<MeshCollider>();
        if (collider != null)
        {
            collider.sharedMesh = null;
            collider.sharedMesh = GetComponent<MeshFilter>().mesh;
        }
        
    }

    // void ApplyCraters(Vector3[] vertices, float radius, int craterCount)
    // {
    //     float craterRadius = radius * 0.5f;
    //     float craterDepth = radius * 1.0f;

    //     for (int i = 0; i < craterCount; i++)
    //     {
    //         Vector3 craterCenter = Random.onUnitSphere * radius;

    //         for (int v = 0; v < vertices.Length; v++)
    //         {
    //             float dist = Vector3.Distance(vertices[v], craterCenter);

    //             if (dist < craterRadius)
    //             {
    //                 float falloff = 1f - (dist / craterRadius);
    //                 float depth = falloff * craterDepth;
    //                 vertices[v] -= vertices[v].normalized * depth;
    //             }
    //         }
    //     }
    // }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        // Find Earth by tag (make sure your Earth GameObject has the "Earth" tag)


        if (earth == null)
        {
            Debug.LogWarning("Earth not found! Make sure there's a GameObject with tag 'Earth'");
        }
    }

    async Task OnTriggerEnter(Collider other)
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        AsteroidImpactData crashData = await GameBackend.Instance.BigBossSimulation(
            rb.linearVelocity.magnitude * GameBackend.Instance.scaleFactor / 10.0f,
            (int) (diameter * GameBackend.Instance.scaleFactor),
            90  
        );
        Debug.Log(crashData.impact_crater.crater_radius_km);
        earth.CrumpleAtWorldPoint(other.ClosestPoint(transform.position), crashData);
        
        Destroy(this.gameObject);
    }
}
