using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePrivateDnsNamespace>))]
public sealed class XAmzTargetCreatePrivateDnsNamespace : OpenStringEnum<XAmzTargetCreatePrivateDnsNamespace>
{
    private XAmzTargetCreatePrivateDnsNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePrivateDnsNamespace Route53AutoNamingV20170314CreatePrivateDnsNamespace = new(
        "Route53AutoNaming_v20170314.CreatePrivateDnsNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314CreatePrivateDnsNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314CreatePrivateDnsNamespace => onRoute53AutoNamingV20170314CreatePrivateDnsNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314CreatePrivateDnsNamespace, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314CreatePrivateDnsNamespace) onRoute53AutoNamingV20170314CreatePrivateDnsNamespace();
        else otherwise(Value);
    }
}
