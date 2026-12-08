using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The highlight type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsKendraFrontendServiceOperationsApi>))]
public sealed class TypeAwsKendraFrontendServiceOperationsApi : OpenStringEnum<TypeAwsKendraFrontendServiceOperationsApi>
{
    private TypeAwsKendraFrontendServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsKendraFrontendServiceOperationsApi Standard = new("STANDARD");

    public static readonly TypeAwsKendraFrontendServiceOperationsApi ThesaurusSynonym = new("THESAURUS_SYNONYM");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onThesaurusSynonym,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == ThesaurusSynonym => onThesaurusSynonym(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onThesaurusSynonym, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == ThesaurusSynonym) onThesaurusSynonym();
        else otherwise(Value);
    }
}
