using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The Amazon Kendra edition used for the index. You decide the edition when you create the index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EditionDescribeIndexResponse>))]
public sealed class EditionDescribeIndexResponse : OpenStringEnum<EditionDescribeIndexResponse>
{
    private EditionDescribeIndexResponse(string value) : base(value)
    {
    }

    public static readonly EditionDescribeIndexResponse DeveloperEdition = new("DEVELOPER_EDITION");

    public static readonly EditionDescribeIndexResponse EnterpriseEdition = new("ENTERPRISE_EDITION");

    public static readonly EditionDescribeIndexResponse GenAiEnterpriseEdition = new("GEN_AI_ENTERPRISE_EDITION");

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
