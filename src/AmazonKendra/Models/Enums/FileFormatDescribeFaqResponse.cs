using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The file format used for the FAQ file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormatDescribeFaqResponse>))]
public sealed class FileFormatDescribeFaqResponse : OpenStringEnum<FileFormatDescribeFaqResponse>
{
    private FileFormatDescribeFaqResponse(string value) : base(value)
    {
    }

    public static readonly FileFormatDescribeFaqResponse Csv = new("CSV");

    public static readonly FileFormatDescribeFaqResponse CsvWithHeader = new("CSV_WITH_HEADER");

    public static readonly FileFormatDescribeFaqResponse Json = new("JSON");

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
