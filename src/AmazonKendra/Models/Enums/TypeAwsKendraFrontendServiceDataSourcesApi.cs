using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of data source repository. For example, SHAREPOINT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsKendraFrontendServiceDataSourcesApi>))]
public sealed class TypeAwsKendraFrontendServiceDataSourcesApi : OpenStringEnum<TypeAwsKendraFrontendServiceDataSourcesApi>
{
    private TypeAwsKendraFrontendServiceDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi S3 = new("S3");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Sharepoint = new("SHAREPOINT");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Database = new("DATABASE");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Salesforce = new("SALESFORCE");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Onedrive = new("ONEDRIVE");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Servicenow = new("SERVICENOW");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Custom = new("CUSTOM");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Confluence = new("CONFLUENCE");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Googledrive = new("GOOGLEDRIVE");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Webcrawler = new("WEBCRAWLER");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Workdocs = new("WORKDOCS");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Fsx = new("FSX");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Slack = new("SLACK");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Box = new("BOX");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Quip = new("QUIP");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Jira = new("JIRA");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Github = new("GITHUB");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Alfresco = new("ALFRESCO");

    public static readonly TypeAwsKendraFrontendServiceDataSourcesApi Template = new("TEMPLATE");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onSharepoint,
        Func<TResult> onDatabase,
        Func<TResult> onSalesforce,
        Func<TResult> onOnedrive,
        Func<TResult> onServicenow,
        Func<TResult> onCustom,
        Func<TResult> onConfluence,
        Func<TResult> onGoogledrive,
        Func<TResult> onWebcrawler,
        Func<TResult> onWorkdocs,
        Func<TResult> onFsx,
        Func<TResult> onSlack,
        Func<TResult> onBox,
        Func<TResult> onQuip,
        Func<TResult> onJira,
        Func<TResult> onGithub,
        Func<TResult> onAlfresco,
        Func<TResult> onTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == Sharepoint => onSharepoint(),
            _ when this == Database => onDatabase(),
            _ when this == Salesforce => onSalesforce(),
            _ when this == Onedrive => onOnedrive(),
            _ when this == Servicenow => onServicenow(),
            _ when this == Custom => onCustom(),
            _ when this == Confluence => onConfluence(),
            _ when this == Googledrive => onGoogledrive(),
            _ when this == Webcrawler => onWebcrawler(),
            _ when this == Workdocs => onWorkdocs(),
            _ when this == Fsx => onFsx(),
            _ when this == Slack => onSlack(),
            _ when this == Box => onBox(),
            _ when this == Quip => onQuip(),
            _ when this == Jira => onJira(),
            _ when this == Github => onGithub(),
            _ when this == Alfresco => onAlfresco(),
            _ when this == Template => onTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3,
        Action onSharepoint,
        Action onDatabase,
        Action onSalesforce,
        Action onOnedrive,
        Action onServicenow,
        Action onCustom,
        Action onConfluence,
        Action onGoogledrive,
        Action onWebcrawler,
        Action onWorkdocs,
        Action onFsx,
        Action onSlack,
        Action onBox,
        Action onQuip,
        Action onJira,
        Action onGithub,
        Action onAlfresco,
        Action onTemplate,
        Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == Sharepoint) onSharepoint();
        else if (this == Database) onDatabase();
        else if (this == Salesforce) onSalesforce();
        else if (this == Onedrive) onOnedrive();
        else if (this == Servicenow) onServicenow();
        else if (this == Custom) onCustom();
        else if (this == Confluence) onConfluence();
        else if (this == Googledrive) onGoogledrive();
        else if (this == Webcrawler) onWebcrawler();
        else if (this == Workdocs) onWorkdocs();
        else if (this == Fsx) onFsx();
        else if (this == Slack) onSlack();
        else if (this == Box) onBox();
        else if (this == Quip) onQuip();
        else if (this == Jira) onJira();
        else if (this == Github) onGithub();
        else if (this == Alfresco) onAlfresco();
        else if (this == Template) onTemplate();
        else otherwise(Value);
    }
}
