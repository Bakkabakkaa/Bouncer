using System;
using UnityEngine;

public class Counter : MonoBehaviour
{
    public int RedGifts { get; set; }
    public int GreenGifts { get; private set; }
    public int BlueGifts { get; private set; }
    public int SnowmanMoves { get; private set; }

    public event Action OnCounterChanged;

    public void AddGift(Gift gift)
    {
        if (IsSameColor(gift.GiftColor, Color.red))
        {
            RedGifts++;
        }
        else if (IsSameColor(gift.GiftColor, Color.green))
        {
            GreenGifts++;
        }
        else if (IsSameColor(gift.GiftColor, Color.blue))
        {
            BlueGifts++;
        }
    }
    
    public void RemoveGift(Gift gift)
    {
        if (IsSameColor(gift.GiftColor, Color.red))
        {
            RedGifts--;
        }
        else if (IsSameColor(gift.GiftColor, Color.green))
        {
            GreenGifts--;
        }
        else if(IsSameColor(gift.GiftColor, Color.blue))
        {
            BlueGifts--;
        }
        
        OnCounterChanged?.Invoke();
    }
    bool IsSameColor(Color a, Color b, float tolerance = 0.01f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }

    public void AddSnowmanMove()
    {
        SnowmanMoves++;
        OnCounterChanged?.Invoke();
    }
}