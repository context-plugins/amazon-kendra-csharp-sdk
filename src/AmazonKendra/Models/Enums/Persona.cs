using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The persona that defines the specific permissions of the user or group in your IAM Identity Center identity source. The available personas or access roles are Owner and Viewer. For more information on these personas, see Providing access to your search page.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Persona>))]
public sealed class Persona : OpenStringEnum<Persona>
{
    private Persona(string value) : base(value)
    {
    }

    public static readonly Persona Owner = new("OWNER");

    public static readonly Persona Viewer = new("VIEWER");

    public TResult Match<TResult>(Func<TResult> onOwner, Func<TResult> onViewer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owner => onOwner(),
            _ when this == Viewer => onViewer(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwner, Action onViewer, Action<string> otherwise)
    {
        if (this == Owner) onOwner();
        else if (this == Viewer) onViewer();
        else otherwise(Value);
    }
}
