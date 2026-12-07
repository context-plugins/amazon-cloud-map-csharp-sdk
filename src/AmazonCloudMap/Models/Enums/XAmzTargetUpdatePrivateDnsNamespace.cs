using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePrivateDnsNamespace>))]
public sealed class XAmzTargetUpdatePrivateDnsNamespace : OpenStringEnum<XAmzTargetUpdatePrivateDnsNamespace>
{
    private XAmzTargetUpdatePrivateDnsNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePrivateDnsNamespace Route53AutoNamingV20170314UpdatePrivateDnsNamespace = new(
        "Route53AutoNaming_v20170314.UpdatePrivateDnsNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdatePrivateDnsNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314UpdatePrivateDnsNamespace => onRoute53AutoNamingV20170314UpdatePrivateDnsNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdatePrivateDnsNamespace, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314UpdatePrivateDnsNamespace) onRoute53AutoNamingV20170314UpdatePrivateDnsNamespace();
        else otherwise(Value);
    }
}
