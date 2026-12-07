using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateService>))]
public sealed class XAmzTargetUpdateService : OpenStringEnum<XAmzTargetUpdateService>
{
    private XAmzTargetUpdateService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateService Route53AutoNamingV20170314UpdateService = new(
        "Route53AutoNaming_v20170314.UpdateService");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdateService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314UpdateService => onRoute53AutoNamingV20170314UpdateService(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdateService, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314UpdateService) onRoute53AutoNamingV20170314UpdateService();
        else otherwise(Value);
    }
}
