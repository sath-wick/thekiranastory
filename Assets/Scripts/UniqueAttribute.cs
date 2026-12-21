using UnityEngine;

public sealed class UniqueAttribute : PropertyAttribute
{
    public readonly bool IgnoreEmpty;
    public readonly bool IgnoreCase;

    public UniqueAttribute(bool ignoreEmpty = true, bool ignoreCase = false)
    {
        IgnoreEmpty = ignoreEmpty;
        IgnoreCase = ignoreCase;
    }
}
