using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The routing policy that you want to apply to all Route 53 DNS records that Cloud Map creates when you register an instance and specify this service. If you want to use this service to register instances that create alias records, specify WEIGHTED for the routing policy. You can specify the following values: MULTIVALUE If you define a health check for the service and the health check is healthy, Route 53 returns the applicable value for up to eight instances. For example, suppose that the service includes configurations for one A record and a health check. You use the service to register 10 ins
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingPolicy>))]
public sealed class RoutingPolicy : OpenStringEnum<RoutingPolicy>
{
    private RoutingPolicy(string value) : base(value)
    {
    }

    public static readonly RoutingPolicy Multivalue = new("MULTIVALUE");

    public static readonly RoutingPolicy Weighted = new("WEIGHTED");

    public TResult Match<TResult>(Func<TResult> onMultivalue,
        Func<TResult> onWeighted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Multivalue => onMultivalue(),
            _ when this == Weighted => onWeighted(),
            _ => otherwise(Value)
        };

    public void Match(Action onMultivalue, Action onWeighted, Action<string> otherwise)
    {
        if (this == Multivalue) onMultivalue();
        else if (this == Weighted) onWeighted();
        else otherwise(Value);
    }
}
