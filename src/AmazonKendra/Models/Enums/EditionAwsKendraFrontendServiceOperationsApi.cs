using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Indicates whether the index is a Enterprise Edition index or a Developer Edition index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EditionAwsKendraFrontendServiceOperationsApi>))]
public sealed class EditionAwsKendraFrontendServiceOperationsApi : OpenStringEnum<EditionAwsKendraFrontendServiceOperationsApi>
{
    private EditionAwsKendraFrontendServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly EditionAwsKendraFrontendServiceOperationsApi DeveloperEdition = new("DEVELOPER_EDITION");

    public static readonly EditionAwsKendraFrontendServiceOperationsApi EnterpriseEdition = new("ENTERPRISE_EDITION");

    public static readonly EditionAwsKendraFrontendServiceOperationsApi GenAiEnterpriseEdition = new(
        "GEN_AI_ENTERPRISE_EDITION");

    public TResult Match<TResult>(Func<TResult> onDeveloperEdition,
        Func<TResult> onEnterpriseEdition,
        Func<TResult> onGenAiEnterpriseEdition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeveloperEdition => onDeveloperEdition(),
            _ when this == EnterpriseEdition => onEnterpriseEdition(),
            _ when this == GenAiEnterpriseEdition => onGenAiEnterpriseEdition(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeveloperEdition,
        Action onEnterpriseEdition,
        Action onGenAiEnterpriseEdition,
        Action<string> otherwise)
    {
        if (this == DeveloperEdition) onDeveloperEdition();
        else if (this == EnterpriseEdition) onEnterpriseEdition();
        else if (this == GenAiEnterpriseEdition) onGenAiEnterpriseEdition();
        else otherwise(Value);
    }
}
