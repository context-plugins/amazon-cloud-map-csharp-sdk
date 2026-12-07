using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource Route53AutoNamingV20170314UntagResource = new(
        "Route53AutoNaming_v20170314.UntagResource");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314UntagResource => onRoute53AutoNamingV20170314UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UntagResource, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314UntagResource) onRoute53AutoNamingV20170314UntagResource();
        else otherwise(Value);
    }
}
