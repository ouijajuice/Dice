using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class LaunchScript : MonoBehaviour
{
    public Button launchButton;
    public GameObject diceObject;
    public GameObject launchPoint;
    public float launchForce = 10f;

    public GameObject closedHand;
    public GameObject openHand;

    public PlayerData playerData;

    private void Start()
    {
        playerData = FindObjectOfType<PlayerData>();
    }

    public void Holding()
    {
        if (playerData.currentDice >= playerData.maxDice)
        {
            Debug.Log("Maximum number of dice reached.");
            return;
        }
        else
        {
            closedHand.SetActive(true);
            openHand.SetActive(false);
        }
    }

    public void NotHolding()
    {
        closedHand.SetActive(false);
        openHand.SetActive(true);
    }

    public void Launch()
    {
        if (playerData.currentDice >= playerData.maxDice)
        {
            Debug.Log("Maximum number of dice reached.");
            return;
        }
        else
        {
            playerData.currentDice++;
            GameObject die = Instantiate(diceObject, launchPoint.transform.position, Random.rotation);
            Rigidbody rb = die.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(launchPoint.transform.forward * launchForce, ForceMode.Impulse);
            }
        }
    }
}
