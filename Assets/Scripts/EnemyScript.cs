using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private LevelManagement levelManagement; // Reference to the LevelManagement script

    public int health; // Health of the enemy

    void OnEnable()
    {
        levelManagement = FindAnyObjectByType<LevelManagement>(); // Find the LevelManagement script in the scene
        health = levelManagement.baseHealth; // Set the enemy's health to the base health from LevelManagement
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            levelManagement.EnemyKilled(); // Notify LevelManagement that the enemy has been killed
            Destroy(gameObject); // Destroy the enemy game object
        }
    }
}
