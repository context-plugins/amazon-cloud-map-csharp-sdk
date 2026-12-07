using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteService>))]
public sealed class XAmzTargetDeleteService : OpenStringEnum<XAmzTargetDeleteService>
{
    private XAmzTargetDeleteService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteService Route53AutoNamingV20170314DeleteService = new(
        "Route53AutoNaming_v20170314.DeleteService");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DeleteService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314DeleteService => onRoute53AutoNamingV20170314DeleteService(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DeleteService, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314DeleteService) onRoute53AutoNamingV20170314DeleteService();
        else otherwise(Value);
    }
}
