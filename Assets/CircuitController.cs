using UnityEngine;
using TMPro;

public class CircuitController : MonoBehaviour
{
    public bool switch1On = false;
    public bool switch2On = false;

    public SpriteRenderer bulb;
    public GameObject bulbGlow;
    public TextMeshProUGUI statusText;

    void Start()
    {
        Debug.Log("Circuit Initialized");
        UpdateCircuit();
    }

    public void ToggleSwitch1()
    {
        switch1On = !switch1On;
        Debug.Log("Switch 1 clicked | State: " + switch1On);
        UpdateCircuit();
    }

    public void ToggleSwitch2()
    {
        switch2On = !switch2On;
        Debug.Log("Switch 2 clicked | State: " + switch2On);
        UpdateCircuit();
    }

    void UpdateCircuit()
    {
        Debug.Log("Updating Circuit | S1: " + switch1On + " S2: " + switch2On);

        bool circuitComplete = switch1On && switch2On;

        // Bulb color
        if (bulb != null)
        {
            bulb.color = circuitComplete ? Color.yellow : Color.gray;
        }

        // Glow
        if (bulbGlow != null)
        {
            bulbGlow.SetActive(circuitComplete);
        }
        else
        {
            Debug.LogWarning("bulbGlow is NOT assigned in Inspector");
        }

        // UI Text
        if (statusText != null)
        {
            statusText.text = circuitComplete ? "Circuit Complete" : "Circuit Open";
        }
    }
}