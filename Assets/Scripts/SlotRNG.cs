using System;

/// <summary>
/// Weighted Random Number Generator (RNG) for unpredictable, configurable reel outcomes.
/// </summary>
/// 

public class SlotRNG
{
    private readonly SymbolData[] _symbols;
    private readonly int _totalWeight;
    private readonly Random _random;

    public SlotRNG(SymbolData[] symbols, Random random = null)
    {
        _symbols = symbols;
        _random = random ?? new Random();

        // Precompute cumulative weight sum so each roll runs in O(n) without reallocating.
        _totalWeight = 0;
        for (int i = 0; i < _symbols.Length; i++)
        {
            if (_symbols[i] != null && _symbols[i].weight > 0)
                _totalWeight += _symbols[i].weight;
        }

        if (_totalWeight <= 0)
            throw new ArgumentException("Total symbol weight must be greater than zero.", nameof(symbols));
    }


    /// Selects one symbol using cumulative weighted probability.
   
    public SymbolData RollSymbol()
    {
        int roll = _random.Next(0, _totalWeight);
        int cumulative = 0;

        for (int i = 0; i < _symbols.Length; i++)
        {
            SymbolData symbol = _symbols[i];

            if (symbol == null || symbol.weight <= 0)
                continue;

            cumulative += symbol.weight;
            if (roll < cumulative)
                return symbol;
        }

        // Fallback if weights were modified unexpectedly at runtime.
        return _symbols[_symbols.Length - 1];
    }

    /// <summary>
    /// Independently rolls outcomes for all reels in a single spin.
    /// </summary>
    public SymbolData[] RollReels(int reelCount)
    {
        if (reelCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(reelCount), "Reel count must be positive.");

        SymbolData[] results = new SymbolData[reelCount];
        for (int i = 0; i < reelCount; i++)
            results[i] = RollSymbol();

        return results;
    }
}