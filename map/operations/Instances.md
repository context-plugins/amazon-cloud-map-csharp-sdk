<!-- Generated file — do not edit; regenerated with the SDK. -->

# Instances — operations

Accessor: `client.Instances` · Source: `src/AmazonCloudMap/Api/Instances.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterInstance(DeregisterInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterInstanceOperationRequest` | `src/AmazonCloudMap/Requests/Instances/DeregisterInstanceOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonCloudMap/Models/Enums/XAmzTarget.cs` |
| `DeregisterInstanceError` | `src/AmazonCloudMap/Errors/DeregisterInstanceError.cs` |

### DiscoverInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverInstances(DiscoverInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DiscoverInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverInstancesOperationRequest` | `src/AmazonCloudMap/Requests/Instances/DiscoverInstancesOperationRequest.cs` |
| `XAmzTargetDiscoverInstances` | `src/AmazonCloudMap/Models/Enums/XAmzTargetDiscoverInstances.cs` |
| `DiscoverInstancesError` | `src/AmazonCloudMap/Errors/DiscoverInstancesError.cs` |

### GetInstance

- **Auth**: `options.Sigv4`
- **Signature**: `GetInstance(GetInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceOperationRequest` | `src/AmazonCloudMap/Requests/Instances/GetInstanceOperationRequest.cs` |
| `XAmzTargetGetInstance` | `src/AmazonCloudMap/Models/Enums/XAmzTargetGetInstance.cs` |
| `GetInstanceError` | `src/AmazonCloudMap/Errors/GetInstanceError.cs` |

### ListInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstances(ListInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstancesOperationRequest` | `src/AmazonCloudMap/Requests/Instances/ListInstancesOperationRequest.cs` |
| `XAmzTargetListInstances` | `src/AmazonCloudMap/Models/Enums/XAmzTargetListInstances.cs` |
| `ListInstancesError` | `src/AmazonCloudMap/Errors/ListInstancesError.cs` |

### RegisterInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterInstance(RegisterInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterInstanceOperationRequest` | `src/AmazonCloudMap/Requests/Instances/RegisterInstanceOperationRequest.cs` |
| `XAmzTargetRegisterInstance` | `src/AmazonCloudMap/Models/Enums/XAmzTargetRegisterInstance.cs` |
| `RegisterInstanceError` | `src/AmazonCloudMap/Errors/RegisterInstanceError.cs` |

