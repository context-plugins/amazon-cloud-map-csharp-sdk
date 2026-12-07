using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudMapNamespacesApi>))]
public sealed class XAmzTargetAwsCloudMapNamespacesApi : OpenStringEnum<XAmzTargetAwsCloudMapNamespacesApi>
{
    private XAmzTargetAwsCloudMapNamespacesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudMapNamespacesApi Route53AutoNamingV20170314DeleteNamespace = new(
        "Route53AutoNaming_v20170314.DeleteNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DeleteNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314DeleteNamespace => onRoute53AutoNamingV20170314DeleteNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DeleteNamespace, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314DeleteNamespace) onRoute53AutoNamingV20170314DeleteNamespace();
        else otherwise(Value);
    }
}
