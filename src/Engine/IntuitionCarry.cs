namespace AutoPalace.Engine;

/// <summary>
/// An Intuition goes on from floor to floor until a hoard is dug up. Until then another does nothing. The game says "You sense
/// the Accursed Hoard" on entering a floor only while one is at work: in 90 floors of a log, all seven came after an unspent one.
/// </summary>
public sealed class IntuitionCarry
{
    public bool AtWork { get; private set; }

    /// <summary>One took effect, or the game shows us that one has.</summary>
    public void Started() => AtWork = true;

    public void HoardDug() => AtWork = false;

    /// <summary>Each set of ten is its own instance.</summary>
    public void NewFloor(int from, int to)
    {
        if (to != from + 1 || to % 10 == 1) AtWork = false;
    }
}
