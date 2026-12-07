using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateHttpNamespace>))]
public sealed class XAmzTargetCreateHttpNamespace : OpenStringEnum<XAmzTargetCreateHttpNamespace>
{
    private XAmzTargetCreateHttpNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateHttpNamespace Route53AutoNamingV20170314CreateHttpNamespace = new(
        "Route53AutoNaming_v20170314.CreateHttpNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314CreateHttpNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314CreateHttpNamespace => onRoute53AutoNamingV20170314CreateHttpNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314CreateHttpNamespace, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314CreateHttpNamespace) onRoute53AutoNamingV20170314CreateHttpNamespace();
        else otherwise(Value);
    }
}
