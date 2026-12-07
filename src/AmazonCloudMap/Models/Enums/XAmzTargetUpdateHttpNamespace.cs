using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateHttpNamespace>))]
public sealed class XAmzTargetUpdateHttpNamespace : OpenStringEnum<XAmzTargetUpdateHttpNamespace>
{
    private XAmzTargetUpdateHttpNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateHttpNamespace Route53AutoNamingV20170314UpdateHttpNamespace = new(
        "Route53AutoNaming_v20170314.UpdateHttpNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdateHttpNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314UpdateHttpNamespace => onRoute53AutoNamingV20170314UpdateHttpNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdateHttpNamespace, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314UpdateHttpNamespace) onRoute53AutoNamingV20170314UpdateHttpNamespace();
        else otherwise(Value);
    }
}
