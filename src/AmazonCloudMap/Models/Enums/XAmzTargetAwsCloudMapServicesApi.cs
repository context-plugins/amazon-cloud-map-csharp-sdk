using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudMapServicesApi>))]
public sealed class XAmzTargetAwsCloudMapServicesApi : OpenStringEnum<XAmzTargetAwsCloudMapServicesApi>
{
    private XAmzTargetAwsCloudMapServicesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudMapServicesApi Route53AutoNamingV20170314CreateService = new(
        "Route53AutoNaming_v20170314.CreateService");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314CreateService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314CreateService => onRoute53AutoNamingV20170314CreateService(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314CreateService, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314CreateService) onRoute53AutoNamingV20170314CreateService();
        else otherwise(Value);
    }
}
