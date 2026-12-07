<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudMap/Api/Operations.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHttpNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateHttpNamespace(CreateHttpNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateHttpNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHttpNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/CreateHttpNamespaceOperationRequest.cs` |
| `XAmzTargetCreateHttpNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetCreateHttpNamespace.cs` |
| `CreateHttpNamespaceError` | `src/AmazonCloudMap/Errors/CreateHttpNamespaceError.cs` |

### CreatePrivateDnsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrivateDnsNamespace(CreatePrivateDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePrivateDnsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrivateDnsNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/CreatePrivateDnsNamespaceOperationRequest.cs` |
| `XAmzTargetCreatePrivateDnsNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetCreatePrivateDnsNamespace.cs` |
| `CreatePrivateDnsNamespaceError` | `src/AmazonCloudMap/Errors/CreatePrivateDnsNamespaceError.cs` |

### CreatePublicDnsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePublicDnsNamespace(CreatePublicDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePublicDnsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePublicDnsNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/CreatePublicDnsNamespaceOperationRequest.cs` |
| `XAmzTargetCreatePublicDnsNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetCreatePublicDnsNamespace.cs` |
| `CreatePublicDnsNamespaceError` | `src/AmazonCloudMap/Errors/CreatePublicDnsNamespaceError.cs` |

### DiscoverInstances2

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverInstances2(DiscoverInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DiscoverInstances2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverInstances2Request` | `src/AmazonCloudMap/Requests/Operations/DiscoverInstances2Request.cs` |
| `XAmzTargetDiscoverInstances` | `src/AmazonCloudMap/Models/Enums/XAmzTargetDiscoverInstances.cs` |
| `DiscoverInstances2Error` | `src/AmazonCloudMap/Errors/DiscoverInstances2Error.cs` |

### DiscoverInstancesRevision

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverInstancesRevision(DiscoverInstancesRevisionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DiscoverInstancesRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverInstancesRevisionOperationRequest` | `src/AmazonCloudMap/Requests/Operations/DiscoverInstancesRevisionOperationRequest.cs` |
| `XAmzTargetDiscoverInstancesRevision` | `src/AmazonCloudMap/Models/Enums/XAmzTargetDiscoverInstancesRevision.cs` |
| `DiscoverInstancesRevisionError` | `src/AmazonCloudMap/Errors/DiscoverInstancesRevisionError.cs` |

### GetInstancesHealthStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetInstancesHealthStatus(GetInstancesHealthStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetInstancesHealthStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstancesHealthStatusOperationRequest` | `src/AmazonCloudMap/Requests/Operations/GetInstancesHealthStatusOperationRequest.cs` |
| `XAmzTargetGetInstancesHealthStatus` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetInstancesHealthStatus.cs` |
| `GetInstancesHealthStatusError` | `src/AmazonCloudMap/Errors/GetInstancesHealthStatusError.cs` |

### GetOperation

- **Auth**: `options.Sigv4`
- **Signature**: `GetOperation(GetOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOperationOperationRequest` | `src/AmazonCloudMap/Requests/Operations/GetOperationOperationRequest.cs` |
| `XAmzTargetGetOperation` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetOperation.cs` |
| `GetOperationError` | `src/AmazonCloudMap/Errors/GetOperationError.cs` |

### ListOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListOperations(ListOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOperationsOperationRequest` | `src/AmazonCloudMap/Requests/Operations/ListOperationsOperationRequest.cs` |
| `XAmzTargetListOperations` | `src/AmazonCloudMap/Models/Enums/XAmzTargetListOperations.cs` |
| `ListOperationsError` | `src/AmazonCloudMap/Errors/ListOperationsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCloudMap/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCloudMap/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCloudMap/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCloudMap/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCloudMap/Errors/UntagResourceError.cs` |

### UpdateHttpNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateHttpNamespace(UpdateHttpNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateHttpNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateHttpNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/UpdateHttpNamespaceOperationRequest.cs` |
| `XAmzTargetUpdateHttpNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdateHttpNamespace.cs` |
| `UpdateHttpNamespaceError` | `src/AmazonCloudMap/Errors/UpdateHttpNamespaceError.cs` |

### UpdateInstanceCustomHealthStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInstanceCustomHealthStatus(UpdateInstanceCustomHealthStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateInstanceCustomHealthStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInstanceCustomHealthStatusOperationRequest` | `src/AmazonCloudMap/Requests/Operations/UpdateInstanceCustomHealthStatusOperationRequest.cs` |
| `XAmzTargetUpdateInstanceCustomHealthStatus` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdateInstanceCustomHealthStatus.cs` |
| `UpdateInstanceCustomHealthStatusError` | `src/AmazonCloudMap/Errors/UpdateInstanceCustomHealthStatusError.cs` |

### UpdatePrivateDnsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePrivateDnsNamespace(UpdatePrivateDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdatePrivateDnsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePrivateDnsNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/UpdatePrivateDnsNamespaceOperationRequest.cs` |
| `XAmzTargetUpdatePrivateDnsNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdatePrivateDnsNamespace.cs` |
| `UpdatePrivateDnsNamespaceError` | `src/AmazonCloudMap/Errors/UpdatePrivateDnsNamespaceError.cs` |

### UpdatePublicDnsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePublicDnsNamespace(UpdatePublicDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdatePublicDnsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePublicDnsNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Operations/UpdatePublicDnsNamespaceOperationRequest.cs` |
| `XAmzTargetUpdatePublicDnsNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetUpdatePublicDnsNamespace.cs` |
| `UpdatePublicDnsNamespaceError` | `src/AmazonCloudMap/Errors/UpdatePublicDnsNamespaceError.cs` |

