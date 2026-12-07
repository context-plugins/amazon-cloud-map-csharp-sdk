using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePublicDnsNamespace>))]
public sealed class XAmzTargetUpdatePublicDnsNamespace : OpenStringEnum<XAmzTargetUpdatePublicDnsNamespace>
{
    private XAmzTargetUpdatePublicDnsNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePublicDnsNamespace Route53AutoNamingV20170314UpdatePublicDnsNamespace = new(
        "Route53AutoNaming_v20170314.UpdatePublicDnsNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdatePublicDnsNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314UpdatePublicDnsNamespace => onRoute53AutoNamingV20170314UpdatePublicDnsNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdatePublicDnsNamespace, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314UpdatePublicDnsNamespace) onRoute53AutoNamingV20170314UpdatePublicDnsNamespace();
        else otherwise(Value);
    }
}
