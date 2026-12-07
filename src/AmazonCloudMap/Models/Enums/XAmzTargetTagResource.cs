using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource Route53AutoNamingV20170314TagResource = new(
        "Route53AutoNaming_v20170314.TagResource");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314TagResource => onRoute53AutoNamingV20170314TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314TagResource, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314TagResource) onRoute53AutoNamingV20170314TagResource();
        else otherwise(Value);
    }
}
