using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The name of the standard object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name Account = new("ACCOUNT");

    public static readonly Name Campaign = new("CAMPAIGN");

    public static readonly Name Case = new("CASE");

    public static readonly Name Contact = new("CONTACT");

    public static readonly Name Contract = new("CONTRACT");

    public static readonly Name Document = new("DOCUMENT");

    public static readonly Name Group = new("GROUP");

    public static readonly Name Idea = new("IDEA");

    public static readonly Name Lead = new("LEAD");

    public static readonly Name Opportunity = new("OPPORTUNITY");

    public static readonly Name Partner = new("PARTNER");

    public static readonly Name Pricebook = new("PRICEBOOK");

    public static readonly Name Product = new("PRODUCT");

    public static readonly Name Profile = new("PROFILE");

    public static readonly Name Solution = new("SOLUTION");

    public static readonly Name Task = new("TASK");

    public static readonly Name User = new("USER");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onCampaign,
        Func<TResult> onCase,
        Func<TResult> onContact,
        Func<TResult> onContract,
        Func<TResult> onDocument,
        Func<TResult> onGroup,
        Func<TResult> onIdea,
        Func<TResult> onLead,
        Func<TResult> onOpportunity,
        Func<TResult> onPartner,
        Func<TResult> onPricebook,
        Func<TResult> onProduct,
        Func<TResult> onProfile,
        Func<TResult> onSolution,
        Func<TResult> onTask,
        Func<TResult> onUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Campaign => onCampaign(),
            _ when this == Case => onCase(),
            _ when this == Contact => onContact(),
            _ when this == Contract => onContract(),
            _ when this == Document => onDocument(),
            _ when this == Group => onGroup(),
            _ when this == Idea => onIdea(),
            _ when this == Lead => onLead(),
            _ when this == Opportunity => onOpportunity(),
            _ when this == Partner => onPartner(),
            _ when this == Pricebook => onPricebook(),
            _ when this == Product => onProduct(),
            _ when this == Profile => onProfile(),
            _ when this == Solution => onSolution(),
            _ when this == Task => onTask(),
            _ when this == User => onUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount,
        Action onCampaign,
        Action onCase,
        Action onContact,
        Action onContract,
        Action onDocument,
        Action onGroup,
        Action onIdea,
        Action onLead,
        Action onOpportunity,
        Action onPartner,
        Action onPricebook,
        Action onProduct,
        Action onProfile,
        Action onSolution,
        Action onTask,
        Action onUser,
        Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Campaign) onCampaign();
        else if (this == Case) onCase();
        else if (this == Contact) onContact();
        else if (this == Contract) onContract();
        else if (this == Document) onDocument();
        else if (this == Group) onGroup();
        else if (this == Idea) onIdea();
        else if (this == Lead) onLead();
        else if (this == Opportunity) onOpportunity();
        else if (this == Partner) onPartner();
        else if (this == Pricebook) onPricebook();
        else if (this == Product) onProduct();
        else if (this == Profile) onProfile();
        else if (this == Solution) onSolution();
        else if (this == Task) onTask();
        else if (this == User) onUser();
        else otherwise(Value);
    }
}
