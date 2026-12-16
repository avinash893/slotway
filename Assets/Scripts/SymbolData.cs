using System;
using UnityEngine;


public enum SymbolType
{
    Seven,   // slot-symbol1 (Jackpot)
    Cherry,  // slot-symbol2
    Bell,    // slot-symbol3
    Bar      // slot-symbol4
}

[Serializable]
public class SymbolData
{
    [Tooltip("The type of the symbol.")]
    public SymbolType symbolType;

    [Tooltip("The name of the symbol for display purposes.")]
    public string symbolName;

    [Tooltip("The sprite representing the symbol in the slot machine.")]
    public Sprite symbolSprite;

    

    [Tooltip("The weight of the symbol for random selection. More weight means more chance to appear in the slot machine.")]
    public int weight = 10; // The weight of the symbol for random selection more weight means more chance to appear in the slot machine

    [Tooltip("Bet multiplier awarded when all 3 reels land on this symbol.")]
    [Min(1)]
    public int payoutMultiplier = 5;

}

