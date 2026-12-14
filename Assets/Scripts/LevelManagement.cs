using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManagement : MonoBehaviour
{
    public int currentLevel = 1; // Current level of the game
    public int baseHealth = 9; // Base health of the current enemy

    public int currentHealth; // Current health of the current enemy

    public PlayerData playerData; // Reference to the PlayerData script

    public int currentDiceTotal = 0;

    private DieTextScript dieTextScript; // Reference to the DieTextScript (FOR GETTING THE TOTAL)

    public int EndOfLevelPauseDuration = 2; // Duration to pause before ending the level
    public bool levelIsEnding = false; // Flag to indicate if the level is ending

    public static List<DiceScript> ActiveDice = new List<DiceScript>(); // List to keep track of active dice in the scene

    public Transform[] endPositions; // Array of end positions for the dice
    [SerializeField] private float moveDuration = 1.0f; // Duration for the dice to move to their end positions

    public bool enemyKilled = false; // Flag to indicate if the enemy has been killed

    private void Start()
    {
        playerData = GetComponent<PlayerData>();
        playerData.currentHealth = playerData.maxHealth; // Initialize player's current health to max health

        dieTextScript = FindObjectOfType<DieTextScript>(); // Find the DieTextScript in the scene
    }
    
    private void Update()
    {
        currentDiceTotal = dieTextScript.total; // Update the current dice total from DieTextScript

        if (playerData.currentDice >= playerData.maxDice && !levelIsEnding)
        {
            for (int i = 0; i < ActiveDice.Count; i++)
            {
                if (ActiveDice[i] != null && ActiveDice[i].IsMoving())
                {
                    
                    return;
                }
            }
            DamageEnemy();

        }
    }

    public void DamageEnemy()
    {
        EnemyScript enemy = FindAnyObjectByType<EnemyScript>();

        if (enemy != null)
        {
            enemy.health -= currentDiceTotal;
            Debug.Log("Enemy damaged! Current Health: " + currentHealth);
            if (enemy.health <= 0 && !enemyKilled)
            {
                EnemyKilled();
            }
        }
    }

    public void EnemyKilled() // Call this method when the enemy is killed
    {
        levelIsEnding = true;
        enemyKilled = true;

        currentLevel++;
        baseHealth += 2; // Increase health by 2 for each level

        StartCoroutine(PauseBeforeEndingLevel());

        Debug.Log("Enemy killed! Current Level: " + currentLevel + ", Base Health: " + baseHealth);
    }

    public void StartNextLevel() // Call this method to start the next level
    {
        currentHealth = baseHealth; // Reset current health to base health for the new level

        Debug.Log("Starting Level: " + currentLevel + ", Current Health: " + currentHealth);

    }

    private IEnumerator PauseBeforeEndingLevel()
    {

        DiceScript[] diceScripts = FindObjectsByType<DiceScript>(FindObjectsSortMode.None); // Find all active dice in the scene

        yield return StartCoroutine(MoveDiceToEndPositions(diceScripts)); // Move all dice to their end positions before pausing

        Debug.Log("Pausing for " + EndOfLevelPauseDuration + " seconds before ending the level.");

        yield return new WaitForSeconds(EndOfLevelPauseDuration); // Pause for 2 seconds before ending the level

        Debug.Log("Ending Level: " + currentLevel);

        StartNextLevel(); // Start the next level after the pause

    }

    private IEnumerator MoveDiceToEndPositions(DiceScript[] dice)
    {
        int count = Mathf.Min(dice.Length, endPositions.Length);

        Vector3[] startPositions = new Vector3[count];

        // 1. Prepare dice: disable physics so they do not collide or spin during movement
        for (int i = 0; i < count; i++)
        {
            startPositions[i] = dice[i].transform.position;

            if (dice[i].TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // 2. Smoothly move positions while preserving rotations
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t); // Ease-in-out curve

            for (int i = 0; i < count; i++)
            {
                dice[i].transform.position = Vector3.Lerp(startPositions[i], endPositions[i].position, smoothT);
            }

            yield return null;
        }

        // 3. Snap precisely to final positions
        for (int i = 0; i < count; i++)
        {
            dice[i].transform.position = endPositions[i].position;
        }
    }

}
