using UnityEngine;
using TMPro; 

public class coin : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private float startCoin = 0;
    [SerializeField] private TMP_Text coinDisplay; 
    public float currentCoin { get; private set; }

    private void Awake()
    {
        currentCoin = startCoin;
        UpdateUI(); 
    }

    public void AddCoin(float _value)
    {
        currentCoin += _value;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (coinDisplay != null)
        {
            coinDisplay.text = currentCoin.ToString();
        }
    }
}