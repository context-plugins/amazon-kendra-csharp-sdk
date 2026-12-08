using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DocumentAttributeValue
{
    /// <summary>
    /// A string, such as "department".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// A list of strings. The default maximum length or number of strings is 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringListValue")]
    public IReadOnlyList<string>? StringListValue { get; init; }

    /// <summary>
    /// A long integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LongValue")]
    public int? LongValue { get; init; }

    /// <summary>
    /// A date expressed as an ISO 8601 string. It is important for the time zone to be included in the ISO 8601 date-time format. For example, 2012-03-25T12:30:10+01:00 is the ISO 8601 date-time format for March 25th 2012 at 12:30PM (plus 10 seconds) in Central European Time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateValue")]
    public DateTimeOffset? DateValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DocumentAttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StringValue.ValueEquals(other.StringValue)
            && StringListValue.ValueEquals(other.StringListValue)
            && LongValue.ValueEquals(other.LongValue)
            && DateValue.ValueEquals(other.DateValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StringValue);
        hash.AddValue(StringListValue);
        hash.AddValue(LongValue);
        hash.AddValue(DateValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
