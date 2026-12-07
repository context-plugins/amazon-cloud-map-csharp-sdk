using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListNamespaces>))]
public sealed class XAmzTargetListNamespaces : OpenStringEnum<XAmzTargetListNamespaces>
{
    private XAmzTargetListNamespaces(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListNamespaces Route53AutoNamingV20170314ListNamespaces = new(
        "Route53AutoNaming_v20170314.ListNamespaces");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314ListNamespaces,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314ListNamespaces => onRoute53AutoNamingV20170314ListNamespaces(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314ListNamespaces, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314ListNamespaces) onRoute53AutoNamingV20170314ListNamespaces();
        else otherwise(Value);
    }
}
