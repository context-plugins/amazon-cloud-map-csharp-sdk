<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServiceAttribute — operations

Accessor: `client.ServiceAttribute` · Source: `src/AmazonCloudMap/Api/ServiceAttribute.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteServiceAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServiceAttributes(DeleteServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteServiceAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceAttributesOperationRequest` | `src/AmazonCloudMap/Requests/ServiceAttribute/DeleteServiceAttributesOperationRequest.cs` |
| `XAmzTargetAwsCloudMapServiceAttributeApi` | `src/AmazonCloudMap/Models/Enums/XAmzTargetAwsCloudMapServiceAttributeApi.cs` |
| `DeleteServiceAttributesError` | `src/AmazonCloudMap/Errors/DeleteServiceAttributesError.cs` |

### GetServiceAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceAttributes(GetServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetServiceAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceAttributesOperationRequest` | `src/AmazonCloudMap/Requests/ServiceAttribute/GetServiceAttributesOperationRequest.cs` |
| `XAmzTargetGetServiceAttributes` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetServiceAttributes.cs` |
| `GetServiceAttributesError` | `src/AmazonCloudMap/Errors/GetServiceAttributesError.cs` |

### UpdateServiceAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServiceAttributes(UpdateServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateServiceAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceAttributesOperationRequest` | `src/AmazonCloudMap/Requests/ServiceAttribute/UpdateServiceAttributesOperationRequest.cs` |
| `XAmzTargetUpdateServiceAttributes` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdateServiceAttributes.cs` |
| `UpdateServiceAttributesError` | `src/AmazonCloudMap/Errors/UpdateServiceAttributesError.cs` |

