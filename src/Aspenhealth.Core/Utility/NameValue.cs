namespace Aspenhealth.Core.Utility;


/// <summary>
/// Can be used to store Name/Value (or Key/Value) pairs.
/// </summary>
[Serializable]
public class NameValue : NameValue<string>
{
    public NameValue()
    {

    }

    public NameValue(string name, string value)
    {
        Name = name;
        Value = value;
    }
}

/// <summary>
/// Can be used to store Name/Value (or Key/Value) pairs.
/// </summary>
[Serializable]
public class NameValue<T>
{
    /// <summary>
    /// Name.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Value.
    /// </summary>
    public T Value { get; set; } = default!;

    public NameValue()
    {

    }

    public NameValue(string name, T value)
    {
        Name = name;
        Value = value;
    }
}

internal enum FormatStringTokenType
{
    ConstantText,
    DynamicValue
}

internal class FormatStringToken
{
    public string Text { get; private set; }

    public FormatStringTokenType Type { get; private set; }

    public FormatStringToken(string text, FormatStringTokenType type)
    {
        Text = text;
        Type = type;
    }
}
