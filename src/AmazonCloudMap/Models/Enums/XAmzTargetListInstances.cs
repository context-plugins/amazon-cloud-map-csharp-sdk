using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInstances>))]
public sealed class XAmzTargetListInstances : OpenStringEnum<XAmzTargetListInstances>
{
    private XAmzTargetListInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInstances Route53AutoNamingV20170314ListInstances = new(
        "Route53AutoNaming_v20170314.ListInstances");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314ListInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314ListInstances => onRoute53AutoNamingV20170314ListInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314ListInstances, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314ListInstances) onRoute53AutoNamingV20170314ListInstances();
        else otherwise(Value);
    }
}
