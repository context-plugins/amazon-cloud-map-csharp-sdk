using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The operator that you want to use to determine whether an operation matches the specified value. Valid values for condition include: EQ: When you specify EQ for the condition, you can specify only one value. EQ is supported for NAMESPACE_ID, SERVICE_ID, STATUS, and TYPE. EQ is the default condition and can be omitted. IN: When you specify IN for the condition, you can specify a list of one or more values. IN is supported for STATUS and TYPE. An operation must match one of the specified values to be returned in the response. BETWEEN: Specify a start date and an end date in Unix date/time format
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionAwsCloudMapOperationsApi>))]
public sealed class ConditionAwsCloudMapOperationsApi : OpenStringEnum<ConditionAwsCloudMapOperationsApi>
{
    private ConditionAwsCloudMapOperationsApi(string value) : base(value)
    {
    }

    public static readonly ConditionAwsCloudMapOperationsApi Eq = new("EQ");

    public static readonly ConditionAwsCloudMapOperationsApi In = new("IN");

    public static readonly ConditionAwsCloudMapOperationsApi Between = new("BETWEEN");

    public static readonly ConditionAwsCloudMapOperationsApi BeginsWith = new("BEGINS_WITH");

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
