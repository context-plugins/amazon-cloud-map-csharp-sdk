using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCloudMap.Core.ErrorResponse;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Core.Response;

internal sealed class RawErrorBodyResponse : IResponse<RawError>
{
    public static RawErrorBodyResponse Instance { get; } = new();

    private RawErrorBodyResponse() { }

    public HttpCompletionOption Completion => HttpCompletionOption.ResponseContentRead;

    public ValueTask<RawError> Map(ResponseContext context, CancellationToken cancellationToken) =>
        new(RawError.Create(context.Response, cancellationToken));
}
