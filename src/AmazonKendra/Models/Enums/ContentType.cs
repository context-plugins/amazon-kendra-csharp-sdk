using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The file type of the document in the Blob field. If you want to index snippets or subsets of HTML documents instead of the entirety of the HTML documents, you must add the HTML start and closing tags (content) around the content.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed class ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType Pdf = new("PDF");

    public static readonly ContentType Html = new("HTML");

    public static readonly ContentType MsWord = new("MS_WORD");

    public static readonly ContentType PlainText = new("PLAIN_TEXT");

    public static readonly ContentType Ppt = new("PPT");

    public static readonly ContentType Rtf = new("RTF");

    public static readonly ContentType Xml = new("XML");

    public static readonly ContentType Xslt = new("XSLT");

    public static readonly ContentType MsExcel = new("MS_EXCEL");

    public static readonly ContentType Csv = new("CSV");

    public static readonly ContentType Json = new("JSON");

    public static readonly ContentType Md = new("MD");

    public TResult Match<TResult>(Func<TResult> onPdf,
        Func<TResult> onHtml,
        Func<TResult> onMsWord,
        Func<TResult> onPlainText,
        Func<TResult> onPpt,
        Func<TResult> onRtf,
        Func<TResult> onXml,
        Func<TResult> onXslt,
        Func<TResult> onMsExcel,
        Func<TResult> onCsv,
        Func<TResult> onJson,
        Func<TResult> onMd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Html => onHtml(),
            _ when this == MsWord => onMsWord(),
            _ when this == PlainText => onPlainText(),
            _ when this == Ppt => onPpt(),
            _ when this == Rtf => onRtf(),
            _ when this == Xml => onXml(),
            _ when this == Xslt => onXslt(),
            _ when this == MsExcel => onMsExcel(),
            _ when this == Csv => onCsv(),
            _ when this == Json => onJson(),
            _ when this == Md => onMd(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf,
        Action onHtml,
        Action onMsWord,
        Action onPlainText,
        Action onPpt,
        Action onRtf,
        Action onXml,
        Action onXslt,
        Action onMsExcel,
        Action onCsv,
        Action onJson,
        Action onMd,
        Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Html) onHtml();
        else if (this == MsWord) onMsWord();
        else if (this == PlainText) onPlainText();
        else if (this == Ppt) onPpt();
        else if (this == Rtf) onRtf();
        else if (this == Xml) onXml();
        else if (this == Xslt) onXslt();
        else if (this == MsExcel) onMsExcel();
        else if (this == Csv) onCsv();
        else if (this == Json) onJson();
        else if (this == Md) onMd();
        else otherwise(Value);
    }
}
