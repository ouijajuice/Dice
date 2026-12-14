using System.Text;
using UnityEngine;

public class DieTextScript : MonoBehaviour
{
    public TMPro.TextMeshProUGUI dieText; // Reference to the TextMeshProUGUI component that displays the die value

    public GameObject dieUIObj_One;
    public GameObject dieUIObj_Two;
    public GameObject dieUIObj_Three;

    private PlayerData playerData;

    public int total = 0;

    void Start()
    {



        playerData = FindObjectOfType<PlayerData>();



    }

    // Update is called once per frame
    void Update()
    {

        if (playerData != null)
        {
            if (playerData.currentDice == 1)
            {
                dieUIObj_One.SetActive(false);
                dieUIObj_Two.SetActive(true);
                dieUIObj_Three.SetActive(true);
            }
            else if (playerData.currentDice == 2)
            {
                dieUIObj_One.SetActive(false);
                dieUIObj_Two.SetActive(false);
                dieUIObj_Three.SetActive(true);
            }
            else if (playerData.currentDice == 3)
            {
                dieUIObj_One.SetActive(false);
                dieUIObj_Two.SetActive(false);
                dieUIObj_Three.SetActive(false);
            }
        }

        DiceScript[] dice = FindObjectsOfType<DiceScript>();

        StringBuilder text = new StringBuilder();
        
        total = 0;

        for (int i = 0; i < dice.Length; i++)
        {
            total += dice[i].currentValue;

            //text.Append(dice[i].currentValue);

            /*
            if (i < dice.Length - 1)
                text.Append(" + ");
            */
        }

        if (dice.Length >= 1)
        {
            text.Append(" Total = ");
            text.Append(total);
        }
        

        dieText.text = text.ToString();
    }
}
