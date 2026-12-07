using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The operator that you want to use to determine whether a service is returned by ListServices. Valid values for Condition include the following: EQ: When you specify EQ, specify one value. EQ is the default condition and can be omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionAwsCloudMapServicesApi>))]
public sealed class ConditionAwsCloudMapServicesApi : OpenStringEnum<ConditionAwsCloudMapServicesApi>
{
    private ConditionAwsCloudMapServicesApi(string value) : base(value)
    {
    }

    public static readonly ConditionAwsCloudMapServicesApi Eq = new("EQ");

    public static readonly ConditionAwsCloudMapServicesApi In = new("IN");

    public static readonly ConditionAwsCloudMapServicesApi Between = new("BETWEEN");

    public static readonly ConditionAwsCloudMapServicesApi BeginsWith = new("BEGINS_WITH");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onIn,
        Func<TResult> onBetween,
        Func<TResult> onBeginsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == In => onIn(),
            _ when this == Between => onBetween(),
            _ when this == BeginsWith => onBeginsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq, Action onIn, Action onBetween, Action onBeginsWith, Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == In) onIn();
        else if (this == Between) onBetween();
        else if (this == BeginsWith) onBeginsWith();
        else otherwise(Value);
    }
}
