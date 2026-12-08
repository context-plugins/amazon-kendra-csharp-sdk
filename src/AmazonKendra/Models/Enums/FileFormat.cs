using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The format of the FAQ input file. You can choose between a basic CSV format, a CSV format that includes customs attributes in a header, and a JSON format that includes custom attributes. The default format is CSV. The format must match the format of the file stored in the S3 bucket identified in the S3Path parameter. For more information, see Adding questions and answers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormat>))]
public sealed class FileFormat : OpenStringEnum<FileFormat>
{
    private FileFormat(string value) : base(value)
    {
    }

    public static readonly FileFormat Csv = new("CSV");

    public static readonly FileFormat CsvWithHeader = new("CSV_WITH_HEADER");

    public static readonly FileFormat Json = new("JSON");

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
