using System;
using UnityEngine;


/// Manages player credits and current bet size, notifying UI listeners via events.

public class PlayerWallet : MonoBehaviour
{
    [Header("Starting Balances")]
    [SerializeField, Min(1)] private int startingCredits = 500;
    [SerializeField, Min(1)] private int defaultBet = 10;

    [Header("Bet Limits")]
    [SerializeField, Min(1)] private int minBet = 5;
    [SerializeField, Min(1)] private int maxBet = 100;
    [SerializeField, Min(1)] private int betStep = 5;

    public int Credits { get; private set; }
    public int CurrentBet { get; private set; }
    public int MinBet => minBet;
    public int MaxBet => maxBet;

    public event Action<int> OnCreditsChanged;
    public event Action<int> OnBetChanged;

    private void Awake()
    {
        Credits = startingCredits;
        CurrentBet = Mathf.Clamp(defaultBet, minBet, maxBet);
    }

    private void Start()
    {
        // Push initial state after all UI listeners subscribe in OnEnable/Awake.
        OnCreditsChanged?.Invoke(Credits);
        OnBetChanged?.Invoke(CurrentBet);
    }

    /// <summary>
    /// Returns true if the player has enough credits to place the current bet.
    /// </summary>
    public bool CanAffordBet()
    {
        return CurrentBet > 0 && Credits >= CurrentBet;
    }

    /// <summary>
    /// Deducts the current bet if affordable; returns false if balance is insufficient.
    /// </summary>
    public bool TryDeductBet()
    {
        if (!CanAffordBet())
            return false;

        Credits -= CurrentBet;
        OnCreditsChanged?.Invoke(Credits);
        return true;
    }

    /// <summary>
    /// Adds winnings or bonus credits to the player's balance.
    /// </summary>
    public void AddCredits(int amount)
    {
        if (amount <= 0)
            return;

        Credits += amount;
        OnCreditsChanged?.Invoke(Credits);
    }

    /// <summary>
    /// Increases the current bet by one step up to maxBet.
    /// </summary>
    public void IncreaseBet()
    {
        SetBet(CurrentBet + betStep);
    }

    /// <summary>
    /// Decreases the current bet by one step down to minBet.
    /// </summary>
    public void DecreaseBet()
    {
        SetBet(CurrentBet - betStep);
    }

    /// <summary>
    /// Resets credits back to startingCredits (e.g., from a refill popup).
    /// </summary>
    public void RefillToStartingCredits()
    {
        Credits = startingCredits;
        OnCreditsChanged?.Invoke(Credits);
    }

    private void SetBet(int newBet)
    {
        int clamped = Mathf.Clamp(newBet, minBet, maxBet);
        if (clamped == CurrentBet)
            return;

        CurrentBet = clamped;
        OnBetChanged?.Invoke(CurrentBet);
    }
}
