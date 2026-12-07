using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetOperation>))]
public sealed class XAmzTargetGetOperation : OpenStringEnum<XAmzTargetGetOperation>
{
    private XAmzTargetGetOperation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetOperation Route53AutoNamingV20170314GetOperation = new(
        "Route53AutoNaming_v20170314.GetOperation");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314GetOperation => onRoute53AutoNamingV20170314GetOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetOperation, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314GetOperation) onRoute53AutoNamingV20170314GetOperation();
        else otherwise(Value);
    }
}
