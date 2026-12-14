using UnityEngine;

public class DiceScript : MonoBehaviour
{
    public int currentValue; // The current value of the die (1-6)
    public Transform[] diceFaces; // Array of GameObjects representing the faces of the die


    private void OnEnable()
    {
        LevelManagement.ActiveDice.Add(this); // Add this die to the list of active dice when enabled
    }

    private void OnDisable()
    {
        LevelManagement.ActiveDice.Remove(this); // Remove this die from the list of active dice when disabled
    }

    public bool IsMoving() // Check if the die is moving
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        return rb.linearVelocity.magnitude > 0.05f || rb.angularVelocity.magnitude > 0.05f;
    }

    private void FixedUpdate()
    {
        currentValue = GetCurrentValue();
    }

    public int GetCurrentValue()
    {
        int highestFace = 0;
        float bestDot = Vector3.Dot(diceFaces[0].up, Vector3.up);

        for (int i = 1; i < diceFaces.Length; i++)
        {
            float dot = Vector3.Dot(diceFaces[i].up, Vector3.up);

            if (dot > bestDot)
            {
                bestDot = dot;
                highestFace = i;
            }
        }

        return highestFace + 1;
    }
}
