using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateInstanceCustomHealthStatus>))]
public sealed class XAmzTargetUpdateInstanceCustomHealthStatus : OpenStringEnum<XAmzTargetUpdateInstanceCustomHealthStatus>
{
    private XAmzTargetUpdateInstanceCustomHealthStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateInstanceCustomHealthStatus Route53AutoNamingV20170314UpdateInstanceCustomHealthStatus = new(
        "Route53AutoNaming_v20170314.UpdateInstanceCustomHealthStatus");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdateInstanceCustomHealthStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314UpdateInstanceCustomHealthStatus => onRoute53AutoNamingV20170314UpdateInstanceCustomHealthStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdateInstanceCustomHealthStatus, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314UpdateInstanceCustomHealthStatus) onRoute53AutoNamingV20170314UpdateInstanceCustomHealthStatus();
        else otherwise(Value);
    }
}
