<!-- Generated file — do not edit; regenerated with the SDK. -->

# Namespaces — operations

Accessor: `client.Namespaces` · Source: `src/AmazonCloudMap/Api/Namespaces.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNamespace(DeleteNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Namespaces/DeleteNamespaceOperationRequest.cs` |
| `XAmzTargetAwsCloudMapNamespacesApi` | `src/AmazonCloudMap/Models/Enums/XAmzTargetAwsCloudMapNamespacesApi.cs` |
| `DeleteNamespaceError` | `src/AmazonCloudMap/Errors/DeleteNamespaceError.cs` |

### GetNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `GetNamespace(GetNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNamespaceOperationRequest` | `src/AmazonCloudMap/Requests/Namespaces/GetNamespaceOperationRequest.cs` |
| `XAmzTargetGetNamespace` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetNamespace.cs` |
| `GetNamespaceError` | `src/AmazonCloudMap/Errors/GetNamespaceError.cs` |

### ListNamespaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListNamespaces(ListNamespacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListNamespacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNamespacesOperationRequest` | `src/AmazonCloudMap/Requests/Namespaces/ListNamespacesOperationRequest.cs` |
| `XAmzTargetListNamespaces` | `src/AmazonCloudMap/Models/Enums/XAmzTargetListNamespaces.cs` |
| `ListNamespacesError` | `src/AmazonCloudMap/Errors/ListNamespacesError.cs` |

