using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of document within the response. For example, a response could include a question-answer that's relevant to the query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeQueryResultItem>))]
public sealed class TypeQueryResultItem : OpenStringEnum<TypeQueryResultItem>
{
    private TypeQueryResultItem(string value) : base(value)
    {
    }

    public static readonly TypeQueryResultItem Document = new("DOCUMENT");

    public static readonly TypeQueryResultItem QuestionAnswer = new("QUESTION_ANSWER");

    public static readonly TypeQueryResultItem Answer = new("ANSWER");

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
