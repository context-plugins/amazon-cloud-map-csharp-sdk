using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget Route53AutoNamingV20170314DeregisterInstance = new(
        "Route53AutoNaming_v20170314.DeregisterInstance");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DeregisterInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314DeregisterInstance => onRoute53AutoNamingV20170314DeregisterInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DeregisterInstance, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314DeregisterInstance) onRoute53AutoNamingV20170314DeregisterInstance();
        else otherwise(Value);
    }
}
