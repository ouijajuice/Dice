using TMPro;
using UnityEngine;

public class DieText : MonoBehaviour
{
    public Transform die;
    public TextMeshPro text;
    public GameObject textAnchor;

    public float heightOffset = 1f;

    private int parentDieValue;

    void Update()
    {
        textAnchor.transform.position = die.position + Vector3.up * heightOffset;
        textAnchor.transform.rotation = Quaternion.identity;
        text.transform.position = textAnchor.transform.position;
        text.transform.LookAt(Camera.main.transform);
        text.transform.Rotate(0, 180, 0);

        UpdateDieText();
    }

    void UpdateDieText()
    {
        parentDieValue = die.GetComponent<DiceScript>().currentValue;
        text.text = parentDieValue.ToString();
    }
}