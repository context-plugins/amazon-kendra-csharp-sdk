using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Shows the type as User or Group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityTypeExperienceEntitiesSummary>))]
public sealed class EntityTypeExperienceEntitiesSummary : OpenStringEnum<EntityTypeExperienceEntitiesSummary>
{
    private EntityTypeExperienceEntitiesSummary(string value) : base(value)
    {
    }

    public static readonly EntityTypeExperienceEntitiesSummary User = new("USER");

    public static readonly EntityTypeExperienceEntitiesSummary Group = new("GROUP");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
