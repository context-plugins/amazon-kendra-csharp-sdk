using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IssueSubEntityFilter>))]
public sealed class IssueSubEntityFilter : OpenStringEnum<IssueSubEntityFilter>
{
    private IssueSubEntityFilter(string value) : base(value)
    {
    }

    public static readonly IssueSubEntityFilter Comments = new("COMMENTS");

    public static readonly IssueSubEntityFilter Attachments = new("ATTACHMENTS");

    public static readonly IssueSubEntityFilter Worklogs = new("WORKLOGS");

    public TResult Match<TResult>(Func<TResult> onComments,
        Func<TResult> onAttachments,
        Func<TResult> onWorklogs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comments => onComments(),
            _ when this == Attachments => onAttachments(),
            _ when this == Worklogs => onWorklogs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComments, Action onAttachments, Action onWorklogs, Action<string> otherwise)
    {
        if (this == Comments) onComments();
        else if (this == Attachments) onAttachments();
        else if (this == Worklogs) onWorklogs();
        else otherwise(Value);
    }
}
