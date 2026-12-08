using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of database engine that runs the database.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatabaseEngineType>))]
public sealed class DatabaseEngineType : OpenStringEnum<DatabaseEngineType>
{
    private DatabaseEngineType(string value) : base(value)
    {
    }

    public static readonly DatabaseEngineType RdsAuroraMysql = new("RDS_AURORA_MYSQL");

    public static readonly DatabaseEngineType RdsAuroraPostgresql = new("RDS_AURORA_POSTGRESQL");

    public static readonly DatabaseEngineType RdsMysql = new("RDS_MYSQL");

    public static readonly DatabaseEngineType RdsPostgresql = new("RDS_POSTGRESQL");

    public TResult Match<TResult>(Func<TResult> onRdsAuroraMysql,
        Func<TResult> onRdsAuroraPostgresql,
        Func<TResult> onRdsMysql,
        Func<TResult> onRdsPostgresql,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RdsAuroraMysql => onRdsAuroraMysql(),
            _ when this == RdsAuroraPostgresql => onRdsAuroraPostgresql(),
            _ when this == RdsMysql => onRdsMysql(),
            _ when this == RdsPostgresql => onRdsPostgresql(),
            _ => otherwise(Value)
        };

    public void Match(Action onRdsAuroraMysql,
        Action onRdsAuroraPostgresql,
        Action onRdsMysql,
        Action onRdsPostgresql,
        Action<string> otherwise)
    {
        if (this == RdsAuroraMysql) onRdsAuroraMysql();
        else if (this == RdsAuroraPostgresql) onRdsAuroraPostgresql();
        else if (this == RdsMysql) onRdsMysql();
        else if (this == RdsPostgresql) onRdsPostgresql();
        else otherwise(Value);
    }
}
