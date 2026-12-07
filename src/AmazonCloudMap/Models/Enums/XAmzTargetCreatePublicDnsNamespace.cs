using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePublicDnsNamespace>))]
public sealed class XAmzTargetCreatePublicDnsNamespace : OpenStringEnum<XAmzTargetCreatePublicDnsNamespace>
{
    private XAmzTargetCreatePublicDnsNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePublicDnsNamespace Route53AutoNamingV20170314CreatePublicDnsNamespace = new(
        "Route53AutoNaming_v20170314.CreatePublicDnsNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314CreatePublicDnsNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314CreatePublicDnsNamespace => onRoute53AutoNamingV20170314CreatePublicDnsNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314CreatePublicDnsNamespace, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314CreatePublicDnsNamespace) onRoute53AutoNamingV20170314CreatePublicDnsNamespace();
        else otherwise(Value);
    }
}
