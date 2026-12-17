using System;
using UnityEngine;

/// <summary>
/// Orchestrates a complete slot spin: validates bet, rolls RNG targets,
/// triggers staggered reel animations, evaluates payouts, and updates the wallet.
/// </summary>
public class SlotMachineController : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private ReelController[] reels;

    [Header("Game Configuration")]
    [Tooltip("Configure all playable symbols, sprites, RNG weights, and payout multipliers.")]
    [SerializeField] private SymbolData[] symbols;

    [Tooltip("Optional classic bonus: pays 1x bet when any 2 reels match.")]
    [SerializeField] private bool enableTwoMatchBonus = true;

    [Header("Timing")]
    [Tooltip("Spin duration (seconds) for the first reel before stopping.")]
    [SerializeField, Min(0.3f)] private float baseSpinDuration = 1.0f;

    [Tooltip("Extra spin time (seconds) added to each subsequent reel for staggered stops.")]
    [SerializeField, Min(0.1f)] private float reelStopStagger = 0.4f;

    [Header("Optional Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip spinSfx;
    [SerializeField] private AudioClip reelStopSfx;
    [SerializeField] private AudioClip winSfx;
    [SerializeField] private AudioClip jackpotSfx;

    private SlotRNG _rng;
    private PayoutEvaluator _evaluator;
    private SymbolData[] _pendingTargets;
    private int _activeBet;
    private int _stoppedReelsCount;

    public bool IsSpinning { get; private set; }
    public SymbolData[] Symbols => symbols;

    public event Action OnSpinStarted;
    public event Action<SymbolData[], PayoutResult> OnSpinCompleted;
    public event Action OnInsufficientCredits;

    private void Awake()
    {
        if (wallet == null)
            throw new InvalidOperationException($"{name}: PlayerWallet reference is missing.");

        if (reels == null || reels.Length == 0)
            throw new InvalidOperationException($"{name}: Assign at least one ReelController.");

        _rng = new SlotRNG(symbols);
        _evaluator = new PayoutEvaluator(enableTwoMatchBonus);

        for (int i = 0; i < reels.Length; i++)
            reels[i].Initialize(symbols);
    }

    private void OnEnable()
    {
        if (reels == null) return;
        for (int i = 0; i < reels.Length; i++)
        {
            if (reels[i] != null)
                reels[i].OnReelStopped += HandleReelStopped;
        }
    }

    private void OnDisable()
    {
        if (reels == null) return;
        for (int i = 0; i < reels.Length; i++)
        {
            if (reels[i] != null)
                reels[i].OnReelStopped -= HandleReelStopped;
        }
    }

    /// <summary>
    /// Attempts to start a spin using the current bet. Returns true if the spin started.
    /// </summary>
    public bool TrySpin()
    {
        if (IsSpinning)
            return false;

        int betSnapshot = wallet.CurrentBet;
        if (!wallet.TryDeductBet())
        {
            OnInsufficientCredits?.Invoke();
            return false;
        }

        IsSpinning = true;
        _activeBet = betSnapshot;
        _stoppedReelsCount = 0;
        _pendingTargets = _rng.RollReels(reels.Length);

        PlayClip(spinSfx);
        OnSpinStarted?.Invoke();

        // Start all reels immediately with staggered durations so they land left-to-right.
        for (int i = 0; i < reels.Length; i++)
        {
            float duration = baseSpinDuration + (i * reelStopStagger);
            reels[i].StartSpin(_pendingTargets[i], duration);
        }

        return true;
    }

    private void HandleReelStopped(ReelController reel, SymbolData landedSymbol)
    {
        PlayClip(reelStopSfx);
        _stoppedReelsCount++;

        if (_stoppedReelsCount < reels.Length)
            return;

        PayoutResult result = _evaluator.Evaluate(_pendingTargets, _activeBet);
        if (result.PayoutAmount > 0)
        {
            wallet.AddCredits(result.PayoutAmount);
            PlayClip(result.IsJackpot ? jackpotSfx : winSfx);
        }

        IsSpinning = false;
        OnSpinCompleted?.Invoke(_pendingTargets, result);
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
