using System.Threading;
using System.Threading.Tasks;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
