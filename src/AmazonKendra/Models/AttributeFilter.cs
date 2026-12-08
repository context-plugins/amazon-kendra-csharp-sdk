using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record AttributeFilter
{
    /// <summary>
    /// Performs a logical AND operation on all filters that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndAllFilters")]
    public IReadOnlyList<AttributeFilter>? AndAllFilters { get; init; }

    /// <summary>
    /// Performs a logical OR operation on all filters that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrAllFilters")]
    public IReadOnlyList<AttributeFilter>? OrAllFilters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotFilter")]
    public AttributeFilter? NotFilter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EqualsTo")]
    public DocumentAttribute? EqualsTo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainsAll")]
    public DocumentAttribute? ContainsAll { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainsAny")]
    public DocumentAttribute? ContainsAny { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreaterThan")]
    public DocumentAttribute? GreaterThan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreaterThanOrEquals")]
    public DocumentAttribute? GreaterThanOrEquals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LessThan")]
    public DocumentAttribute? LessThan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LessThanOrEquals")]
    public DocumentAttribute? LessThanOrEquals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AndAllFilters.ValueEquals(other.AndAllFilters)
            && OrAllFilters.ValueEquals(other.OrAllFilters)
            && NotFilter.ValueEquals(other.NotFilter)
            && EqualsTo.ValueEquals(other.EqualsTo)
            && ContainsAll.ValueEquals(other.ContainsAll)
            && ContainsAny.ValueEquals(other.ContainsAny)
            && GreaterThan.ValueEquals(other.GreaterThan)
            && GreaterThanOrEquals.ValueEquals(other.GreaterThanOrEquals)
            && LessThan.ValueEquals(other.LessThan)
            && LessThanOrEquals.ValueEquals(other.LessThanOrEquals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AndAllFilters);
        hash.AddValue(OrAllFilters);
        hash.AddValue(NotFilter);
        hash.AddValue(EqualsTo);
        hash.AddValue(ContainsAll);
        hash.AddValue(ContainsAny);
        hash.AddValue(GreaterThan);
        hash.AddValue(GreaterThanOrEquals);
        hash.AddValue(LessThan);
        hash.AddValue(LessThanOrEquals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
