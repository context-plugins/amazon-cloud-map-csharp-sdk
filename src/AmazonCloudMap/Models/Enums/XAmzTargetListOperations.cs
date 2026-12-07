using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListOperations>))]
public sealed class XAmzTargetListOperations : OpenStringEnum<XAmzTargetListOperations>
{
    private XAmzTargetListOperations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListOperations Route53AutoNamingV20170314ListOperations = new(
        "Route53AutoNaming_v20170314.ListOperations");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314ListOperations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314ListOperations => onRoute53AutoNamingV20170314ListOperations(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314ListOperations, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314ListOperations) onRoute53AutoNamingV20170314ListOperations();
        else otherwise(Value);
    }
}
