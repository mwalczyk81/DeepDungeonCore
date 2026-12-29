using System.Collections.Generic;
using AutoPalace.Game;

namespace AutoPalace.Engine;

/// <summary>Whether using one of three to take a coffer's would do nothing.</summary>
public static class OvercapRule
{
    /// <summary>
    /// These work once for a whole floor (this one or the next): a second changes nothing. Steel and Strength aren't here,
    /// a second one gives them their full time back.
    /// </summary>
    public static bool AlreadyWorking(Pomander p, IReadOnlySet<Pomander> usedThisFloor, bool active)
        => p switch
        {
            // Affluence and Flight act on the next floor: in effect here says nothing about the one after.
            Pomander.Affluence or Pomander.Flight or Pomander.Alteration => usedThisFloor.Contains(p),
            Pomander.Intuition or Pomander.Safety or Pomander.Sight or Pomander.Fortune => active || usedThisFloor.Contains(p),
            _ => false,
        };
}
