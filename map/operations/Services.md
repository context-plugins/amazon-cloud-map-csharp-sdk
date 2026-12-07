<!-- Generated file — do not edit; regenerated with the SDK. -->

# Services — operations

Accessor: `client.Services` · Source: `src/AmazonCloudMap/Api/Services.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService

- **Auth**: `options.Sigv4`
- **Signature**: `CreateService(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceOperationRequest` | `src/AmazonCloudMap/Requests/Services/CreateServiceOperationRequest.cs` |
| `XAmzTargetAwsCloudMapServicesApi` | `src/AmazonCloudMap/Models/Enums/XAmzTargetAwsCloudMapServicesApi.cs` |
| `CreateServiceError` | `src/AmazonCloudMap/Errors/CreateServiceError.cs` |

### DeleteService

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteService(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceOperationRequest` | `src/AmazonCloudMap/Requests/Services/DeleteServiceOperationRequest.cs` |
| `XAmzTargetDeleteService` | `src/AmazonCloudMap/Models/Enums/XAmzTargetDeleteService.cs` |
| `DeleteServiceError` | `src/AmazonCloudMap/Errors/DeleteServiceError.cs` |

### GetService

- **Auth**: `options.Sigv4`
- **Signature**: `GetService(GetServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceOperationRequest` | `src/AmazonCloudMap/Requests/Services/GetServiceOperationRequest.cs` |
| `XAmzTargetGetService` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetService.cs` |
| `GetServiceError` | `src/AmazonCloudMap/Errors/GetServiceError.cs` |

### ListServices

- **Auth**: `options.Sigv4`
- **Signature**: `ListServices(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServicesOperationRequest` | `src/AmazonCloudMap/Requests/Services/ListServicesOperationRequest.cs` |
| `XAmzTargetListServices` | `src/AmazonCloudMap/Models/Enums/XAmzTargetListServices.cs` |
| `ListServicesError` | `src/AmazonCloudMap/Errors/ListServicesError.cs` |

### UpdateService

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateService(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceOperationRequest` | `src/AmazonCloudMap/Requests/Services/UpdateServiceOperationRequest.cs` |
| `XAmzTargetUpdateService` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdateService.cs` |
| `UpdateServiceError` | `src/AmazonCloudMap/Errors/UpdateServiceError.cs` |

