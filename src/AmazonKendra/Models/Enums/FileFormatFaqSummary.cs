using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The file type used to create the FAQ.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormatFaqSummary>))]
public sealed class FileFormatFaqSummary : OpenStringEnum<FileFormatFaqSummary>
{
    private FileFormatFaqSummary(string value) : base(value)
    {
    }

    public static readonly FileFormatFaqSummary Csv = new("CSV");

    public static readonly FileFormatFaqSummary CsvWithHeader = new("CSV_WITH_HEADER");

    public static readonly FileFormatFaqSummary Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onCsv,
        Func<TResult> onCsvWithHeader,
        Func<TResult> onJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == CsvWithHeader => onCsvWithHeader(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onCsvWithHeader, Action onJson, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == CsvWithHeader) onCsvWithHeader();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
