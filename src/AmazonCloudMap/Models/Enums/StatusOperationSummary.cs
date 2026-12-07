using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The status of the operation. Values include the following: SUBMITTED: This is the initial state immediately after you submit a request. PENDING: Cloud Map is performing the operation. SUCCESS: The operation succeeded. FAIL: The operation failed. For the failure reason, see ErrorMessage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOperationSummary>))]
public sealed class StatusOperationSummary : OpenStringEnum<StatusOperationSummary>
{
    private StatusOperationSummary(string value) : base(value)
    {
    }

    public static readonly StatusOperationSummary Submitted = new("SUBMITTED");

    public static readonly StatusOperationSummary Pending = new("PENDING");

    public static readonly StatusOperationSummary Success = new("SUCCESS");

    public static readonly StatusOperationSummary Fail = new("FAIL");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onPending,
        Func<TResult> onSuccess,
        Func<TResult> onFail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Pending => onPending(),
            _ when this == Success => onSuccess(),
            _ when this == Fail => onFail(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted, Action onPending, Action onSuccess, Action onFail, Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Pending) onPending();
        else if (this == Success) onSuccess();
        else if (this == Fail) onFail();
        else otherwise(Value);
    }
}
