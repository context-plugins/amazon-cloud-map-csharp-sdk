using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// Specify the services that you want to get using one of the following. NAMESPACE_ID: Gets the services associated with the specified namespace. RESOURCE_OWNER: Gets the services associated with the namespaces created by your Amazon Web Services account or by other accounts. This can be used to filter for services created in a shared namespace. For more information about shared namespaces, see Cross-account Cloud Map namespace sharing in the Cloud Map Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsCloudMapServicesApi>))]
public sealed class NameAwsCloudMapServicesApi : OpenStringEnum<NameAwsCloudMapServicesApi>
{
    private NameAwsCloudMapServicesApi(string value) : base(value)
    {
    }

    public static readonly NameAwsCloudMapServicesApi NamespaceId = new("NAMESPACE_ID");

    public static readonly NameAwsCloudMapServicesApi ResourceOwner = new("RESOURCE_OWNER");

    public TResult Match<TResult>(Func<TResult> onNamespaceId,
        Func<TResult> onResourceOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NamespaceId => onNamespaceId(),
            _ when this == ResourceOwner => onResourceOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onNamespaceId, Action onResourceOwner, Action<string> otherwise)
    {
        if (this == NamespaceId) onNamespaceId();
        else if (this == ResourceOwner) onResourceOwner();
        else otherwise(Value);
    }
}
