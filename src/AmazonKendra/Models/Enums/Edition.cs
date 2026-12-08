using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The Amazon Kendra edition to use for the index. Choose DEVELOPER_EDITION for indexes intended for development, testing, or proof of concept. Use ENTERPRISE_EDITION for production. Use GEN_AI_ENTERPRISE_EDITION for creating generative AI applications. Once you set the edition for an index, it can't be changed. The Edition parameter is optional. If you don't supply a value, the default is ENTERPRISE_EDITION. For more information on quota limits for Gen AI Enterprise Edition, Enterprise Edition, and Developer Edition indices, see Quotas.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Edition>))]
public sealed class Edition : OpenStringEnum<Edition>
{
    private Edition(string value) : base(value)
    {
    }

    public static readonly Edition DeveloperEdition = new("DEVELOPER_EDITION");

    public static readonly Edition EnterpriseEdition = new("ENTERPRISE_EDITION");

    public static readonly Edition GenAiEnterpriseEdition = new("GEN_AI_ENTERPRISE_EDITION");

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
