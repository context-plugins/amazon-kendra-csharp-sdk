using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListQuerySuggestionsBlockLists>))]
public sealed class XAmzTargetListQuerySuggestionsBlockLists : OpenStringEnum<XAmzTargetListQuerySuggestionsBlockLists>
{
    private XAmzTargetListQuerySuggestionsBlockLists(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListQuerySuggestionsBlockLists AwsKendraFrontendServiceListQuerySuggestionsBlockLists = new(
        "AWSKendraFrontendService.ListQuerySuggestionsBlockLists");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListQuerySuggestionsBlockLists,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListQuerySuggestionsBlockLists => onAwsKendraFrontendServiceListQuerySuggestionsBlockLists(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListQuerySuggestionsBlockLists, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceListQuerySuggestionsBlockLists) onAwsKendraFrontendServiceListQuerySuggestionsBlockLists();
        else otherwise(Value);
    }
}
