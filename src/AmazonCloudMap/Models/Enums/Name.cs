using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// Specify the namespaces that you want to get using one of the following. TYPE: Gets the namespaces of the specified type. NAME: Gets the namespaces with the specified name. HTTP_NAME: Gets the namespaces with the specified HTTP name. RESOURCE_OWNER: Gets the namespaces created by your Amazon Web Services account or by other accounts. This can be used to filter for shared namespaces. For more information about shared namespaces, see Cross-account Cloud Map namespace sharing in the Cloud Map Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name Type = new("TYPE");

    public static readonly Name NameMember = new("NAME");

    public static readonly Name HttpName = new("HTTP_NAME");

    public static readonly Name ResourceOwner = new("RESOURCE_OWNER");

    public TResult Match<TResult>(Func<TResult> onType,
        Func<TResult> onNameMember,
        Func<TResult> onHttpName,
        Func<TResult> onResourceOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Type => onType(),
            _ when this == NameMember => onNameMember(),
            _ when this == HttpName => onHttpName(),
            _ when this == ResourceOwner => onResourceOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onType,
        Action onNameMember,
        Action onHttpName,
        Action onResourceOwner,
        Action<string> otherwise)
    {
        if (this == Type) onType();
        else if (this == NameMember) onNameMember();
        else if (this == HttpName) onHttpName();
        else if (this == ResourceOwner) onResourceOwner();
        else otherwise(Value);
    }
}
