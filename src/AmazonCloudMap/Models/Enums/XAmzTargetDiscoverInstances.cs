using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDiscoverInstances>))]
public sealed class XAmzTargetDiscoverInstances : OpenStringEnum<XAmzTargetDiscoverInstances>
{
    private XAmzTargetDiscoverInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDiscoverInstances Route53AutoNamingV20170314DiscoverInstances = new(
        "Route53AutoNaming_v20170314.DiscoverInstances");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DiscoverInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314DiscoverInstances => onRoute53AutoNamingV20170314DiscoverInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DiscoverInstances, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314DiscoverInstances) onRoute53AutoNamingV20170314DiscoverInstances();
        else otherwise(Value);
    }
}
