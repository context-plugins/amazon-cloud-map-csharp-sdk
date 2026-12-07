using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The new status of the instance, HEALTHY or UNHEALTHY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateInstanceCustomHealthStatusRequest>))]
public sealed class StatusUpdateInstanceCustomHealthStatusRequest : OpenStringEnum<StatusUpdateInstanceCustomHealthStatusRequest>
{
    private StatusUpdateInstanceCustomHealthStatusRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateInstanceCustomHealthStatusRequest Healthy = new("HEALTHY");

    public static readonly StatusUpdateInstanceCustomHealthStatusRequest Unhealthy = new("UNHEALTHY");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
