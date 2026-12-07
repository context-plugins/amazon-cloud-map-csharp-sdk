using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The type of the resource, which indicates the type of value that Route 53 returns in response to DNS queries. You can specify values for Type in the following combinations: A AAAA A and AAAA SRV CNAME If you want Cloud Map to create a Route 53 alias record when you register an instance, specify A or AAAA for Type. You specify other settings, such as the IP address for A and AAAA records, when you register an instance. For more information, see RegisterInstance. The following values are supported: A Route 53 returns the IP address of the resource in IPv4 format, such as 192.0.2.44. AAAA Route 5
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudMapServicesApi>))]
public sealed class TypeAwsCloudMapServicesApi : OpenStringEnum<TypeAwsCloudMapServicesApi>
{
    private TypeAwsCloudMapServicesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudMapServicesApi Srv = new("SRV");

    public static readonly TypeAwsCloudMapServicesApi A = new("A");

    public static readonly TypeAwsCloudMapServicesApi Aaaa = new("AAAA");

    public static readonly TypeAwsCloudMapServicesApi Cname = new("CNAME");

    public TResult Match<TResult>(Func<TResult> onSrv,
        Func<TResult> onA,
        Func<TResult> onAaaa,
        Func<TResult> onCname,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Srv => onSrv(),
            _ when this == A => onA(),
            _ when this == Aaaa => onAaaa(),
            _ when this == Cname => onCname(),
            _ => otherwise(Value)
        };

    public void Match(Action onSrv, Action onA, Action onAaaa, Action onCname, Action<string> otherwise)
    {
        if (this == Srv) onSrv();
        else if (this == A) onA();
        else if (this == Aaaa) onAaaa();
        else if (this == Cname) onCname();
        else otherwise(Value);
    }
}
