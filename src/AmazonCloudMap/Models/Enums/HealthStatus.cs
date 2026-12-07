using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The health status of the instances that you want to discover. This parameter is ignored for services that don't have a health check configured, and all instances are returned. HEALTHY Returns healthy instances. UNHEALTHY Returns unhealthy instances. ALL Returns all instances. HEALTHY_OR_ELSE_ALL Returns healthy instances, unless none are reporting a healthy state. In that case, return all instances. This is also called failing open.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthStatus>))]
public sealed class HealthStatus : OpenStringEnum<HealthStatus>
{
    private HealthStatus(string value) : base(value)
    {
    }

    public static readonly HealthStatus Healthy = new("HEALTHY");

    public static readonly HealthStatus Unhealthy = new("UNHEALTHY");

    public static readonly HealthStatus All = new("ALL");

    public static readonly HealthStatus HealthyOrElseAll = new("HEALTHY_OR_ELSE_ALL");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<TResult> onAll,
        Func<TResult> onHealthyOrElseAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == All => onAll(),
            _ when this == HealthyOrElseAll => onHealthyOrElseAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy,
        Action onUnhealthy,
        Action onAll,
        Action onHealthyOrElseAll,
        Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == All) onAll();
        else if (this == HealthyOrElseAll) onHealthyOrElseAll();
        else otherwise(Value);
    }
}
