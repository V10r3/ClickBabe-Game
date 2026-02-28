using UnityEngine;
using TMPro;

public class ClickCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text currencyText;
    [SerializeField] private int counter;
    private int multiplier = 1;

    public int Counter => counter;
    public int Multiplier => multiplier;

    public void AddClicks(int amount)
    {
        counter += amount;
        UpdateDisplay();
    }

    public void RemoveClicks(int amount)
    {
        counter -= amount;
        UpdateDisplay();
    }

    public void IncreaseMultiplier(int amount)
    {
        multiplier += amount;
    }

    public void MultiplyMultiplier(int factor)
    {
        multiplier *= factor;
    }

    public bool CanAfford(int cost)
    {
        return counter >= cost;
    }

    private void UpdateDisplay()
    {
        if (currencyText != null)
        {
            currencyText.text = counter.ToString();
        }
    }

    private void Start()
    {
        UpdateDisplay();
    }
}