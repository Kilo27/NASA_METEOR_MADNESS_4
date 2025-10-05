using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class AsteroidListManager : MonoBehaviour {

    [Header("UI References")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private AsteroidListButton asteroidButtonPrefab;


    private List<AsteroidDataClass> allAsteroids = new List<AsteroidDataClass>();
    private Queue<GameObject> buttonPool = new Queue<GameObject>();
    // private List<GameObject> activeButtons = new List<GameObject>();

    private void Start()
    {
        LoadAsteroidData();
        InitializeButtons();

    }

    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.R))
    //     {   
    //         GameBackend.Instance.GetAsteroids(DateTime.Now, 5, 
    //             (asteroids) => {
    //                 Debug.Log($"Received {asteroids.Count} asteroids from backend");
    //                 //allAsteroids.Add(asteroids);
    //                 InitializeButtons();
    //             },
    //             (error) => {
    //                 Debug.LogError($"Error fetching asteroids: {error}");
    //             });
    //     }
    // }


   [SerializeField] public int maxButtons = 40;
    private List<AsteroidListButton> activeButtons = new List<AsteroidListButton>();

        private void InitializeButtons()
        {
            foreach (var data in allAsteroids)
            {
                // Instantiate new button
                AsteroidListButton prefab = Instantiate(asteroidButtonPrefab, contentParent);
                Debug.Log(data.ToString());
                // prefab.Setup(data);
                // activeButtons.Add(prefab);

                // // If we exceed limit, disable the oldest
                // if (activeButtons.Count > maxButtons)
                // {
                //     var oldest = activeButtons[0];
                //     oldest.gameObject.SetActive(false); // or Destroy(oldest.gameObject);
                //     activeButtons.RemoveAt(0);
                // }
            }
        }

    
    private void LoadAsteroidData()
    {
        // Load your JSON data here
        TextAsset jsonFile = Resources.Load<TextAsset>("neos");
        if (jsonFile != null)
        {
            string[] lines = jsonFile.text.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    Debug.Log(line);
                    AsteroidDataClass asteroid = JsonUtility.FromJson<AsteroidDataClass>(line);
                    Debug.Log(asteroid);
                    allAsteroids.Add(asteroid);
                }
            }
        }
        
        Debug.Log($"Loaded {allAsteroids.Count} asteroids");
    }
}