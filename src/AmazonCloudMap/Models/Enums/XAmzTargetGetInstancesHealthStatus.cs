using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInstancesHealthStatus>))]
public sealed class XAmzTargetGetInstancesHealthStatus : OpenStringEnum<XAmzTargetGetInstancesHealthStatus>
{
    private XAmzTargetGetInstancesHealthStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInstancesHealthStatus Route53AutoNamingV20170314GetInstancesHealthStatus = new(
        "Route53AutoNaming_v20170314.GetInstancesHealthStatus");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetInstancesHealthStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314GetInstancesHealthStatus => onRoute53AutoNamingV20170314GetInstancesHealthStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetInstancesHealthStatus, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314GetInstancesHealthStatus) onRoute53AutoNamingV20170314GetInstancesHealthStatus();
        else otherwise(Value);
    }
}
