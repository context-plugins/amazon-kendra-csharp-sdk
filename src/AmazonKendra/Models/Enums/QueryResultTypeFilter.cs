using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Sets the type of query result or response. Only results for the specified type are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryResultTypeFilter>))]
public sealed class QueryResultTypeFilter : OpenStringEnum<QueryResultTypeFilter>
{
    private QueryResultTypeFilter(string value) : base(value)
    {
    }

    public static readonly QueryResultTypeFilter Document = new("DOCUMENT");

    public static readonly QueryResultTypeFilter QuestionAnswer = new("QUESTION_ANSWER");

    public static readonly QueryResultTypeFilter Answer = new("ANSWER");

    public TResult Match<TResult>(Func<TResult> onDocument,
        Func<TResult> onQuestionAnswer,
        Func<TResult> onAnswer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Document => onDocument(),
            _ when this == QuestionAnswer => onQuestionAnswer(),
            _ when this == Answer => onAnswer(),
            _ => otherwise(Value)
        };

    public void Match(Action onDocument, Action onQuestionAnswer, Action onAnswer, Action<string> otherwise)
    {
        if (this == Document) onDocument();
        else if (this == QuestionAnswer) onQuestionAnswer();
        else if (this == Answer) onAnswer();
        else otherwise(Value);
    }
}
