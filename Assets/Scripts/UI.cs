using System;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _redGiftsText;
    [SerializeField] private TextMeshProUGUI _greenGiftsText;
    [SerializeField] private TextMeshProUGUI _blueGiftsText;
    [SerializeField] private TextMeshProUGUI _SnowmanMovesText;

    private Counter _counter;

    private void Awake()
    {
        _counter = GetComponent<Counter>();
    }

    public void UpdateUI()
    {
        _redGiftsText.text = _counter.RedGifts.ToString();
        _greenGiftsText.text = _counter.GreenGifts.ToString();
        _blueGiftsText.text = _counter.BlueGifts.ToString();
        _SnowmanMovesText.text = _counter.SnowmanMoves.ToString();
    }

    private void OnEnable()
    {
        _counter.OnCounterChanged += UpdateUI;
    }

    private void OnDisable()
    {
        _counter.OnCounterChanged -= UpdateUI;
    }
}