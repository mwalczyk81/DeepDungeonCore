using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AutoPalace.Engine;

/// <summary>
/// Ways between possible traps that were found and not taken, too long or waking someone. Looking for one step by step takes
/// a second or two of standing still, and a few yalms on it mostly ends the same way.
/// </summary>
public sealed class WayRefused
{
    /// <summary>From this far off the way there may well be another one.</summary>
    private const float ElsewhereFrom = 30f;
    /// <summary>A monster that has moved more than this isn't in the same place any more.</summary>
    private const float Stays = 3f;

    private readonly Dictionary<Vector3, (Vector3 From, float TooLongBy, List<(ulong Id, Vector3 At)> InTheWay)> refused = [];

    public void Clear() => refused.Clear();

    public void Add(Vector3 goal, Vector3 from, float tooLongBy, IEnumerable<(ulong Id, Vector3 At)> inTheWay)
        => refused[goal] = (from, tooLongBy, inTheWay.ToList());

    /// <summary>Whether nothing has changed since: one of the same monsters still in the way, or not enough closer.</summary>
    /// <param name="asleepAt">Where that monster sleeps now, null once it's dead, gone or in the fight.</param>
    public bool Stands(Vector3 goal, Vector3 at, Func<ulong, Vector3?> asleepAt)
    {
        if (!refused.TryGetValue(goal, out var r) || Vector3.Distance(at, r.From) >= ElsewhereFrom) return false;
        if (r.InTheWay.Any(m => asleepAt(m.Id) is { } now && Vector3.Distance(now, m.At) <= Stays)) return true;
        return r.TooLongBy > 0 && Vector3.Distance(r.From, goal) - Vector3.Distance(at, goal) < r.TooLongBy;
    }
}
