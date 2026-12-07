using System.Net.Http;

namespace AmazonCloudMap.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
