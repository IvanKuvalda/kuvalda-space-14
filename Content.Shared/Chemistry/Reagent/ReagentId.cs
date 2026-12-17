using Content.Shared.FixedPoint;
using Robust.Shared.Serialization;
// DS14: removed unused System.Linq import

namespace Content.Shared.Chemistry.Reagent;

/// <summary>
/// Struct used to uniquely identify a reagent. This is usually just a ReagentPrototype id string, however some reagents
/// contain additional data (e.g., blood could store DNA data).
/// </summary>
[Serializable, NetSerializable]
[DataDefinition]
public partial struct ReagentId : IEquatable<ReagentId>
{
    // TODO rename data field.
    [DataField("ReagentId", required: true)]
    public string Prototype { get; private set; }

    /// <summary>
    /// Any additional data that is unique to this reagent type. E.g., for blood this could be DNA data.
    /// </summary>
    [DataField("data")]
    public List<ReagentData>? Data { get; private set; } = new();

    public ReagentId(string prototype, List<ReagentData>? data)
    {
        Prototype = prototype;
        Data = data ?? new();
    }

    public ReagentId()
    {
        Prototype = default!;
        Data = new();
    }

    public List<ReagentData> EnsureReagentData()
    {
        return (Data != null) ? Data : new List<ReagentData>();
    }

    public bool Equals(ReagentId other)
    {
        if (Prototype != other.Prototype)
            return false;

        if (Data == null)
            return other.Data == null;

        if (other.Data == null)
            return false;

        // DS14-start: LINQ Except allocated two hash sets and two iterators for every
        // reagent comparison. Reagent data lists are tiny (usually 0-2 entries), so a
        // direct two-way scan is both allocation-free and faster. Keep the original
        // order-insensitive, duplicate-sensitive semantics.
        if (Data.Count != other.Data.Count)
            return false;

        foreach (var data in Data)
        {
            if (!other.Data.Contains(data))
                return false;
        }

        foreach (var data in other.Data)
        {
            if (!Data.Contains(data))
                return false;
        }

        return true;
        // DS14-end
    }

    public bool Equals(string prototype, List<ReagentData>? otherData = null)
    {
        if (Prototype != prototype)
            return false;

        if (Data == null)
            return otherData == null;

        return Data.Equals(otherData);
    }

    public override bool Equals(object? obj)
    {
        return obj is ReagentId other && Equals(other);
    }

    public override int GetHashCode()
    {
        // We need to make sure we take the hash code of Data by value in order
        // for hashed key lookups to work properly
        var hash = 17;
        unchecked
        {
            // DS14-start: avoid Data?.Count/Data ?? [] allocations/branching in hot path
            if (Data != null)
            {
                foreach (var data in Data)
                {
                    hash = hash * 23 + data.GetHashCode();
                }
            }
            // DS14-end
        }

        return HashCode.Combine(Prototype, hash);
    }

    public string ToString(FixedPoint2 quantity)
    {
        return $"{Prototype}:{quantity}";
    }

    public override string ToString()
    {
        return $"{Prototype}";
    }

    public static bool operator ==(ReagentId left, ReagentId right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(ReagentId left, ReagentId right)
    {
        return !(left == right);
    }
}
