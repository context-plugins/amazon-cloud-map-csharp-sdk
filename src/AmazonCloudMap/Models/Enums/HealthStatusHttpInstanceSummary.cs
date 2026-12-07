using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// If you configured health checking in the service, the current health status of the service instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthStatusHttpInstanceSummary>))]
public sealed class HealthStatusHttpInstanceSummary : OpenStringEnum<HealthStatusHttpInstanceSummary>
{
    private HealthStatusHttpInstanceSummary(string value) : base(value)
    {
    }

    public static readonly HealthStatusHttpInstanceSummary Healthy = new("HEALTHY");

    public static readonly HealthStatusHttpInstanceSummary Unhealthy = new("UNHEALTHY");

    public static readonly HealthStatusHttpInstanceSummary Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action onUnknown, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
