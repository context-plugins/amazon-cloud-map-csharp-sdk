using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDiscoverInstancesRevision>))]
public sealed class XAmzTargetDiscoverInstancesRevision : OpenStringEnum<XAmzTargetDiscoverInstancesRevision>
{
    private XAmzTargetDiscoverInstancesRevision(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDiscoverInstancesRevision Route53AutoNamingV20170314DiscoverInstancesRevision = new(
        "Route53AutoNaming_v20170314.DiscoverInstancesRevision");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DiscoverInstancesRevision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314DiscoverInstancesRevision => onRoute53AutoNamingV20170314DiscoverInstancesRevision(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DiscoverInstancesRevision, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314DiscoverInstancesRevision) onRoute53AutoNamingV20170314DiscoverInstancesRevision();
        else otherwise(Value);
    }
}
