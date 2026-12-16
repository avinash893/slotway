using System;


/// result returned by PayoutEvaluator after checking a spin's landed symbols.

public readonly struct PayoutResult
{
    public bool IsWin { get; }
    public bool IsJackpot { get; }
    public int PayoutAmount { get; }
    public string Message { get; }

    public PayoutResult(bool isWin, bool isJackpot, int payoutAmount, string message)
    {
        IsWin = isWin;
        IsJackpot = isJackpot;
        PayoutAmount = payoutAmount;
        Message = message;
    }
}

/// Plain C# evaluator that checks reel outcomes against win conditions and computes payouts.

public class PayoutEvaluator
{
  

    /// <summary>
    /// Evaluates the landed symbols for a spin and calculates the payout for the given bet.
    /// </summary>
    public PayoutResult Evaluate(SymbolData[] results, int bet)
    {
        if (results == null || results.Length == 0 || bet <= 0)
            return new PayoutResult(false, false, 0, "Invalid spin.");

        for (int i = 0; i < results.Length; i++)
        {
            if (results[i] == null)
                return new PayoutResult(false, false, 0, "Invalid symbol result.");
        }

        // Core win rule: all reels landed on the same symbol type.
        if (AreAllMatching(results))
        {
            SymbolData matched = results[0];
            int payout = bet * matched.payoutMultiplier;
            bool isJackpot = matched.symbolType == SymbolType.Seven;


            string label = string.IsNullOrEmpty(matched.symbolName) ? matched.symbolType.ToString() : matched.symbolName;
            string message = isJackpot
                ? $"JACKPOT! {results.Length}x {label} (+{payout})"
                : $"WIN! {results.Length}x {label} (+{payout})";

            return new PayoutResult(true, isJackpot, payout, message);
        }


        return new PayoutResult(false, false, 0, "Try Again!");
    }

    private static bool AreAllMatching(SymbolData[] results)
    {
        SymbolType firstType = results[0].symbolType;
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i].symbolType != firstType)
                return false;
        }
        return true;
    }


}
