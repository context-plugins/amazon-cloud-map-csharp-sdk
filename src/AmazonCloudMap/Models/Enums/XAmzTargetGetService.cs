using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetService>))]
public sealed class XAmzTargetGetService : OpenStringEnum<XAmzTargetGetService>
{
    private XAmzTargetGetService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetService Route53AutoNamingV20170314GetService = new(
        "Route53AutoNaming_v20170314.GetService");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314GetService => onRoute53AutoNamingV20170314GetService(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetService, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314GetService) onRoute53AutoNamingV20170314GetService();
        else otherwise(Value);
    }
}
