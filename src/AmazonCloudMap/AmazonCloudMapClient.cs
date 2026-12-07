using System.Net.Http;
using AmazonCloudMap.Api;
using AmazonCloudMap.Core;
using AmazonCloudMap.Core.Configuration;
using AmazonCloudMap.Core.Logging;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Cloud Map. 5 operation(s).
/// </summary>
public sealed class AmazonCloudMapClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudMapClient(HttpClient httpClient, AmazonCloudMapClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudMapClient/2017-03-14 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-03-14"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUD_MAP_LOG"),
            "AmazonCloudMapClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Instances Instances => field ??= new Instances(_rawClient, _server, _auth);

    public Namespaces Namespaces => field ??= new Namespaces(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ServiceAttribute ServiceAttribute => field ??= new ServiceAttribute(_rawClient, _server, _auth);

    public Services Services => field ??= new Services(_rawClient, _server, _auth);
}
