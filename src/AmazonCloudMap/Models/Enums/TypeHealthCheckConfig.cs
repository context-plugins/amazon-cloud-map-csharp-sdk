using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The type of health check that you want to create, which indicates how Route 53 determines whether an endpoint is healthy. You can't change the value of Type after you create a health check. You can create the following types of health checks: HTTP: Route 53 tries to establish a TCP connection. If successful, Route 53 submits an HTTP request and waits for an HTTP status code of 200 or greater and less than 400. HTTPS: Route 53 tries to establish a TCP connection. If successful, Route 53 submits an HTTPS request and waits for an HTTP status code of 200 or greater and less than 400. If you specif
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHealthCheckConfig>))]
public sealed class TypeHealthCheckConfig : OpenStringEnum<TypeHealthCheckConfig>
{
    private TypeHealthCheckConfig(string value) : base(value)
    {
    }

    public static readonly TypeHealthCheckConfig Http = new("HTTP");

    public static readonly TypeHealthCheckConfig Https = new("HTTPS");

    public static readonly TypeHealthCheckConfig Tcp = new("TCP");

    public TResult Match<TResult>(Func<TResult> onHttp,
        Func<TResult> onHttps,
        Func<TResult> onTcp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ when this == Tcp => onTcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action onTcp, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else if (this == Tcp) onTcp();
        else otherwise(Value);
    }
}
