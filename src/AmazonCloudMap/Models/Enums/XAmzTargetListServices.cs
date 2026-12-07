using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListServices>))]
public sealed class XAmzTargetListServices : OpenStringEnum<XAmzTargetListServices>
{
    private XAmzTargetListServices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListServices Route53AutoNamingV20170314ListServices = new(
        "Route53AutoNaming_v20170314.ListServices");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314ListServices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314ListServices => onRoute53AutoNamingV20170314ListServices(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314ListServices, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314ListServices) onRoute53AutoNamingV20170314ListServices();
        else otherwise(Value);
    }
}
