using System.Collections;
using UnityEngine;

public class UIDiceRandomizer : MonoBehaviour
{
    public Sprite[] diceSprites; // Array of dice face sprites
    public float randomizeInterval = 0.2f; // Interval between randomizations

    private Sprite currentSprite;

    private void Start()
    {
        StartCoroutine(RandomizeDiceFace());
    }

    private IEnumerator RandomizeDiceFace()
    {
        while (true)
        {
            int randomIndex = Random.Range(0, diceSprites.Length);
            while (diceSprites[randomIndex] == currentSprite)
            {
                randomIndex = Random.Range(0, diceSprites.Length);
            }
            GetComponent<UnityEngine.UI.Image>().sprite = diceSprites[randomIndex];
            currentSprite = diceSprites[randomIndex];
            yield return new WaitForSeconds(randomizeInterval);
        }
    }
}
