using UnityEngine;

public class AsteroidGenerator : MonoBehaviour
{

    [SerializeField] private Asteroid asteroidPrefab;
    void Start()
    {
        AsteroidCreationUI.instance.OnCreateAsteroid += OnCreateAsteroid;
    }

    private async void OnCreateAsteroid(object sender, int id)
    {
        Debug.Log("Hello!!!");
        Asteroid asteroid = Instantiate(asteroidPrefab, transform);
        asteroid.transform.position = new Vector3(15, 0, 0);

        AsteroidData data = await GameBackend.Instance.GetAsteroidInfo(id);

        Debug.Log($"Hee hee hee haw {id}");

        if (data == null)
        {
            Debug.LogError($"Failed to retrieve asteroid data for ID {id}");
            return;
        }

        asteroid.data = new AsteroidData();

        await asteroid.InitializeMesh(data); // ✅ now this happens AFTER data is ready

        Debug.Log(data);

    }

}
