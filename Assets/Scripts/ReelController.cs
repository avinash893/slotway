using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls smooth vertical reel spinning, target landing, and bounce-settle animation for a single reel.
/// </summary>
public class ReelController : MonoBehaviour
{
    [Header("Reel Layout")]
    [Tooltip("Odd number of Image slots ordered top to bottom inside a RectMask2D ")]
    [SerializeField] private Image[] symbolSlots;

    [Tooltip("Vertical distance in UI pixels between adjacent symbol slots.")]
    [SerializeField, Min(10f)] private float symbolSpacing = 110f;

    [Header("Spin Feel")]
    [Tooltip("Peak downward scroll speed in pixels per second.")]
    [SerializeField, Min(100f)] private float spinSpeed = 1600f;

    [Tooltip("Time in seconds to decelerate and land once the target symbol is queued.")]
    [SerializeField, Min(0.1f)] private float settleDuration = 0.35f;

    [Tooltip("Subtle downward overshoot in pixels before snapping back to center.")]
    [SerializeField, Min(0f)] private float bounceOvershoot = 12f;

    [SerializeField, Min(0.05f)] private float bounceDuration = 0.12f;

    private SymbolData[] _symbolPool;
    private SymbolData[] _slotData;
    private Coroutine _spinRoutine;

    public bool IsSpinning { get; private set; }
    public SymbolData CurrentCenterSymbol { get; private set; }

    /// <summary>
    /// Fired when this reel finishes landing and settling on its target symbol.
    /// </summary>
    public event Action<ReelController, SymbolData> OnReelStopped;

    private int CenterIndex => symbolSlots.Length / 2;

    /// <summary>
    /// Populates the reel with initial random symbols from the configured pool.
    /// </summary>
    public void Initialize(SymbolData[] symbolPool)
    {
        if (symbolPool == null || symbolPool.Length == 0)
            throw new ArgumentException("Symbol pool cannot be null or empty.", nameof(symbolPool));

        if (symbolSlots == null || symbolSlots.Length < 3 || symbolSlots.Length % 2 == 0)
            throw new InvalidOperationException($"{name}: symbolSlots must contain an odd count >= 3");

        _symbolPool = symbolPool;
        _slotData = new SymbolData[symbolSlots.Length];

        for (int i = 0; i < symbolSlots.Length; i++)
        {
            SymbolData randomSymbol = GetRandomVisualSymbol();
            _slotData[i] = randomSymbol;
            symbolSlots[i].sprite = randomSymbol.symbolSprite;
        }

        CurrentCenterSymbol = _slotData[CenterIndex];
        ApplySlotPositions(0f);
    }

    /// <summary>
    /// Starts spinning the reel for spinDuration seconds and smoothly lands on targetSymbol.
    /// </summary>
    public void StartSpin(SymbolData targetSymbol, float spinDuration)
    {
        if (targetSymbol == null)
            throw new ArgumentNullException(nameof(targetSymbol));

        if (_symbolPool == null || _symbolPool.Length == 0)
            throw new InvalidOperationException($"{name}: ReelController must be initialized before spinning.");

        if (_spinRoutine != null)
            StopCoroutine(_spinRoutine);

        _spinRoutine = StartCoroutine(SpinRoutine(targetSymbol, Mathf.Max(0.2f, spinDuration)));
    }

    private IEnumerator SpinRoutine(SymbolData targetSymbol, float spinDuration)
    {
        IsSpinning = true;

        float elapsed = 0f;
        float stepOffset = 0f;

        // Phase 1: Continuous high-speed spin using visual filler symbols.
        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;
            stepOffset += spinSpeed * Time.deltaTime;

            while (stepOffset >= symbolSpacing)
            {
                stepOffset -= symbolSpacing;
                ShiftSlotsDown(GetRandomVisualSymbol());
            }

            ApplySlotPositions(stepOffset);
            yield return null;
        }

        // Phase 2: Queue the predetermined RNG target at the top slot and ease it into the center slot.
        int shiftsRemaining = CenterIndex + 1;
        float totalRemainingDistance = (shiftsRemaining * symbolSpacing) - stepOffset;
        float previousTravel = 0f;
        bool targetQueued = false;

        float settleElapsed = 0f;
        while (settleElapsed < settleDuration)
        {
            settleElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(settleElapsed / settleDuration);

            // Cubic ease-out gives a natural mechanical deceleration into the stop position.
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            float currentTravel = eased * totalRemainingDistance;
            float delta = currentTravel - previousTravel;
            previousTravel = currentTravel;

            stepOffset += delta;
            while (stepOffset >= symbolSpacing && shiftsRemaining > 0)
            {
                stepOffset -= symbolSpacing;

                SymbolData incoming = !targetQueued ? targetSymbol : GetRandomVisualSymbol();
                targetQueued = true;
                ShiftSlotsDown(incoming);
                shiftsRemaining--;
            }

            ApplySlotPositions(stepOffset);
            yield return null;
        }

        // Guarantee exact target alignment if floating-point rounding left a tiny sub-pixel remainder.
        while (shiftsRemaining > 0)
        {
            SymbolData incoming = !targetQueued ? targetSymbol : GetRandomVisualSymbol();
            targetQueued = true;
            ShiftSlotsDown(incoming);
            shiftsRemaining--;
        }

        // Phase 3: Brief overshoot bounce for tactile reel-stop feedback.
        if (bounceOvershoot > 0f && bounceDuration > 0f)
        {
            float halfBounce = bounceDuration * 0.5f;
            float bounceElapsed = 0f;

            while (bounceElapsed < bounceDuration)
            {
                bounceElapsed += Time.deltaTime;
                float pingPong = bounceElapsed <= halfBounce
                    ? bounceElapsed / halfBounce
                    : 1f - ((bounceElapsed - halfBounce) / halfBounce);

                ApplySlotPositions(Mathf.Lerp(0f, bounceOvershoot, pingPong));
                yield return null;
            }
        }

        ApplySlotPositions(0f);
        CurrentCenterSymbol = targetSymbol;
        IsSpinning = false;
        _spinRoutine = null;

        OnReelStopped?.Invoke(this, targetSymbol);
    }

    private void ShiftSlotsDown(SymbolData newTopSymbol)
    {
        for (int i = _slotData.Length - 1; i > 0; i--)
        {
            _slotData[i] = _slotData[i - 1];
            symbolSlots[i].sprite = _slotData[i].symbolSprite;
        }

        _slotData[0] = newTopSymbol;
        symbolSlots[0].sprite = newTopSymbol.symbolSprite;
    }

    private void ApplySlotPositions(float stepOffset)
    {
        int center = CenterIndex;
        for (int i = 0; i < symbolSlots.Length; i++)
        {
            RectTransform rt = symbolSlots[i].rectTransform;
            Vector2 pos = rt.anchoredPosition;
            pos.y = (center - i) * symbolSpacing - stepOffset;
            rt.anchoredPosition = pos;
        }
    }

    private SymbolData GetRandomVisualSymbol()
    {
        return _symbolPool[UnityEngine.Random.Range(0, _symbolPool.Length)];
    }
}
