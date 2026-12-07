# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudMapClient](src/AmazonCloudMap/AmazonCloudMapClient.cs)

## Instances

> Source: [Instances](src/AmazonCloudMap/Api/Instances.cs)

<details>
<summary><code>Task DeregisterInstance(DeregisterInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the Amazon Route 53 DNS records and health check, if any, that Cloud Map created for the specified instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instances.DeregisterInstance(new DeregisterInstanceOperationRequest
    {
        XAmzTarget = XAmzTarget.Route53AutoNamingV20170314DeregisterInstance,
    });
}
catch (ApiException<DeregisterInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterInstanceOperationRequest](src/AmazonCloudMap/Requests/Instances/DeregisterInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DeregisterInstanceError](src/AmazonCloudMap/Errors/DeregisterInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverInstances(DiscoverInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovers registered instances for a specified namespace and service. You can use DiscoverInstances to discover instances for any type of namespace. DiscoverInstances returns a randomized list of instances allowing customers to distribute traffic evenly across instances. For public and private DNS namespaces, you can also use DNS queries to discover instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instances.DiscoverInstances(new DiscoverInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetDiscoverInstances.Route53AutoNamingV20170314DiscoverInstances,
    });
}
catch (ApiException<DiscoverInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverInstancesOperationRequest](src/AmazonCloudMap/Requests/Instances/DiscoverInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DiscoverInstancesError](src/AmazonCloudMap/Errors/DiscoverInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInstance(GetInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specified instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instances.GetInstance(new GetInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetGetInstance.Route53AutoNamingV20170314GetInstance,
    });
}
catch (ApiException<GetInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstanceOperationRequest](src/AmazonCloudMap/Requests/Instances/GetInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetInstanceError](src/AmazonCloudMap/Errors/GetInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstances(ListInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists summary information about the instances that you registered by using a specified service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instances.ListInstances(new ListInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetListInstances.Route53AutoNamingV20170314ListInstances,
    });
}
catch (ApiException<ListInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstancesOperationRequest](src/AmazonCloudMap/Requests/Instances/ListInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[ListInstancesError](src/AmazonCloudMap/Errors/ListInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterInstance(RegisterInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates one or more records and, optionally, creates a health check based on the settings in a specified service. When you submit a RegisterInstance request, the following occurs: For each DNS record that you define in the service that's specified by ServiceId, a record is created or updated in the hosted zone that's associated with the corresponding namespace. If the service includes HealthCheckConfig, a health check is created based on the settings in the health check configuration. The health check, if any, is associated with each of the new or updated records. One RegisterInstance request must complete before you can submit another request and specify the same service ID and instance ID. For more information, see CreateService. When Cloud Map receives a DNS query for the specified DNS name, it returns the applicable value: If the health check is healthy: returns all the records If the health check is unhealthy: returns the applicable value for the last healthy instance If you didn't specify a health check configuration: returns all the records For the current quota on the number of instances that you can register using the same namespace and using the same service, s

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instances.RegisterInstance(new RegisterInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterInstance.Route53AutoNamingV20170314RegisterInstance,
    });
}
catch (ApiException<RegisterInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterInstanceOperationRequest](src/AmazonCloudMap/Requests/Instances/RegisterInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[RegisterInstanceError](src/AmazonCloudMap/Errors/RegisterInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Namespaces

> Source: [Namespaces](src/AmazonCloudMap/Api/Namespaces.cs)

<details>
<summary><code>Task DeleteNamespace(DeleteNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a namespace from the current account. If the namespace still contains one or more services, the request fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Namespaces.DeleteNamespace(new DeleteNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudMapNamespacesApi.Route53AutoNamingV20170314DeleteNamespace,
    });
}
catch (ApiException<DeleteNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNamespaceOperationRequest](src/AmazonCloudMap/Requests/Namespaces/DeleteNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DeleteNamespaceError](src/AmazonCloudMap/Errors/DeleteNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetNamespace(GetNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Namespaces.GetNamespace(new GetNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetGetNamespace.Route53AutoNamingV20170314GetNamespace,
    });
}
catch (ApiException<GetNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNamespaceOperationRequest](src/AmazonCloudMap/Requests/Namespaces/GetNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetNamespaceError](src/AmazonCloudMap/Errors/GetNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListNamespaces(ListNamespacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists summary information about the namespaces that were created by the current Amazon Web Services account and shared with the current Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Namespaces.ListNamespaces(new ListNamespacesOperationRequest
    {
        XAmzTarget = XAmzTargetListNamespaces.Route53AutoNamingV20170314ListNamespaces,
    });
}
catch (ApiException<ListNamespacesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNamespacesOperationRequest](src/AmazonCloudMap/Requests/Namespaces/ListNamespacesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[ListNamespacesError](src/AmazonCloudMap/Errors/ListNamespacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudMap/Api/Operations.cs)

<details>
<summary><code>Task CreateHttpNamespace(CreateHttpNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an HTTP namespace. Service instances registered using an HTTP namespace can be discovered using a DiscoverInstances request but can't be discovered using DNS. For the current quota on the number of namespaces that you can create using the same Amazon Web Services account, see Cloud Map quotas in the Cloud Map Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateHttpNamespace(new CreateHttpNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreateHttpNamespace.Route53AutoNamingV20170314CreateHttpNamespace,
    });
}
catch (ApiException<CreateHttpNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHttpNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/CreateHttpNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[CreateHttpNamespaceError](src/AmazonCloudMap/Errors/CreateHttpNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePrivateDnsNamespace(CreatePrivateDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a private namespace based on DNS, which is visible only inside a specified Amazon VPC. The namespace defines your service naming scheme. For example, if you name your namespace example.com and name your service backend, the resulting DNS name for the service is backend.example.com. Service instances that are registered using a private DNS namespace can be discovered using either a DiscoverInstances request or using DNS. For the current quota on the number of namespaces that you can create using the same Amazon Web Services account, see Cloud Map quotas in the Cloud Map Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreatePrivateDnsNamespace(new CreatePrivateDnsNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePrivateDnsNamespace.Route53AutoNamingV20170314CreatePrivateDnsNamespace,
    });
}
catch (ApiException<CreatePrivateDnsNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrivateDnsNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/CreatePrivateDnsNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[CreatePrivateDnsNamespaceError](src/AmazonCloudMap/Errors/CreatePrivateDnsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePublicDnsNamespace(CreatePublicDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a public namespace based on DNS, which is visible on the internet. The namespace defines your service naming scheme. For example, if you name your namespace example.com and name your service backend, the resulting DNS name for the service is backend.example.com. You can discover instances that were registered with a public DNS namespace by using either a DiscoverInstances request or using DNS. For the current quota on the number of namespaces that you can create using the same Amazon Web Services account, see Cloud Map quotas in the Cloud Map Developer Guide. The CreatePublicDnsNamespace API operation is not supported in the Amazon Web Services GovCloud (US) Regions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreatePublicDnsNamespace(new CreatePublicDnsNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePublicDnsNamespace.Route53AutoNamingV20170314CreatePublicDnsNamespace,
    });
}
catch (ApiException<CreatePublicDnsNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePublicDnsNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/CreatePublicDnsNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[CreatePublicDnsNamespaceError](src/AmazonCloudMap/Errors/CreatePublicDnsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverInstances2(DiscoverInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovers registered instances for a specified namespace and service. You can use DiscoverInstances to discover instances for any type of namespace. DiscoverInstances returns a randomized list of instances allowing customers to distribute traffic evenly across instances. For public and private DNS namespaces, you can also use DNS queries to discover instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DiscoverInstances2(new DiscoverInstances2Request
    {
        XAmzTarget = XAmzTargetDiscoverInstances.Route53AutoNamingV20170314DiscoverInstances,
    });
}
catch (ApiException<DiscoverInstances2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverInstances2Request](src/AmazonCloudMap/Requests/Operations/DiscoverInstances2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DiscoverInstances2Error](src/AmazonCloudMap/Errors/DiscoverInstances2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverInstancesRevision(DiscoverInstancesRevisionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovers the increasing revision associated with an instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DiscoverInstancesRevision(new DiscoverInstancesRevisionOperationRequest
    {
        XAmzTarget = XAmzTargetDiscoverInstancesRevision.Route53AutoNamingV20170314DiscoverInstancesRevision,
    });
}
catch (ApiException<DiscoverInstancesRevisionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverInstancesRevisionOperationRequest](src/AmazonCloudMap/Requests/Operations/DiscoverInstancesRevisionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DiscoverInstancesRevisionError](src/AmazonCloudMap/Errors/DiscoverInstancesRevisionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInstancesHealthStatus(GetInstancesHealthStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the current health status (Healthy, Unhealthy, or Unknown) of one or more instances that are associated with a specified service. There's a brief delay between when you register an instance and when the health status for the instance is available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetInstancesHealthStatus(new GetInstancesHealthStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetInstancesHealthStatus.Route53AutoNamingV20170314GetInstancesHealthStatus,
    });
}
catch (ApiException<GetInstancesHealthStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstancesHealthStatusOperationRequest](src/AmazonCloudMap/Requests/Operations/GetInstancesHealthStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetInstancesHealthStatusError](src/AmazonCloudMap/Errors/GetInstancesHealthStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOperation(GetOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about any operation that returns an operation ID in the response, such as a CreateHttpNamespace request. To get a list of operations that match specified criteria, see ListOperations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetOperation(new GetOperationOperationRequest
    {
        XAmzTarget = XAmzTargetGetOperation.Route53AutoNamingV20170314GetOperation,
    });
}
catch (ApiException<GetOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOperationOperationRequest](src/AmazonCloudMap/Requests/Operations/GetOperationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetOperationError](src/AmazonCloudMap/Errors/GetOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListOperations(ListOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists operations that match the criteria that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListOperations(new ListOperationsOperationRequest
    {
        XAmzTarget = XAmzTargetListOperations.Route53AutoNamingV20170314ListOperations,
    });
}
catch (ApiException<ListOperationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOperationsOperationRequest](src/AmazonCloudMap/Requests/Operations/ListOperationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[ListOperationsError](src/AmazonCloudMap/Errors/ListOperationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tags for the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.Route53AutoNamingV20170314ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonCloudMap/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCloudMap/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.Route53AutoNamingV20170314TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonCloudMap/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCloudMap/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.Route53AutoNamingV20170314UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonCloudMap/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCloudMap/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateHttpNamespace(UpdateHttpNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an HTTP namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateHttpNamespace(new UpdateHttpNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateHttpNamespace.Route53AutoNamingV20170314UpdateHttpNamespace,
    });
}
catch (ApiException<UpdateHttpNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateHttpNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/UpdateHttpNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdateHttpNamespaceError](src/AmazonCloudMap/Errors/UpdateHttpNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateInstanceCustomHealthStatus(UpdateInstanceCustomHealthStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a request to change the health status of a custom health check to healthy or unhealthy. You can use UpdateInstanceCustomHealthStatus to change the status only for custom health checks, which you define using HealthCheckCustomConfig when you create a service. You can't use it to change the status for Route 53 health checks, which you define using HealthCheckConfig. For more information, see HealthCheckCustomConfig.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateInstanceCustomHealthStatus(new UpdateInstanceCustomHealthStatusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateInstanceCustomHealthStatus.Route53AutoNamingV20170314UpdateInstanceCustomHealthStatus,
    });
}
catch (ApiException<UpdateInstanceCustomHealthStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateInstanceCustomHealthStatusOperationRequest](src/AmazonCloudMap/Requests/Operations/UpdateInstanceCustomHealthStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdateInstanceCustomHealthStatusError](src/AmazonCloudMap/Errors/UpdateInstanceCustomHealthStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePrivateDnsNamespace(UpdatePrivateDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a private DNS namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePrivateDnsNamespace(new UpdatePrivateDnsNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdatePrivateDnsNamespace.Route53AutoNamingV20170314UpdatePrivateDnsNamespace,
    });
}
catch (ApiException<UpdatePrivateDnsNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePrivateDnsNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/UpdatePrivateDnsNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdatePrivateDnsNamespaceError](src/AmazonCloudMap/Errors/UpdatePrivateDnsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePublicDnsNamespace(UpdatePublicDnsNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a public DNS namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdatePublicDnsNamespace(new UpdatePublicDnsNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdatePublicDnsNamespace.Route53AutoNamingV20170314UpdatePublicDnsNamespace,
    });
}
catch (ApiException<UpdatePublicDnsNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePublicDnsNamespaceOperationRequest](src/AmazonCloudMap/Requests/Operations/UpdatePublicDnsNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdatePublicDnsNamespaceError](src/AmazonCloudMap/Errors/UpdatePublicDnsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServiceAttribute

> Source: [ServiceAttribute](src/AmazonCloudMap/Api/ServiceAttribute.cs)

<details>
<summary><code>Task DeleteServiceAttributes(DeleteServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specific attributes associated with a service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceAttribute.DeleteServiceAttributes(new DeleteServiceAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudMapServiceAttributeApi.Route53AutoNamingV20170314DeleteServiceAttributes,
    });
}
catch (ApiException<DeleteServiceAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceAttributesOperationRequest](src/AmazonCloudMap/Requests/ServiceAttribute/DeleteServiceAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceAttributesError](src/AmazonCloudMap/Errors/DeleteServiceAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetServiceAttributes(GetServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the attributes associated with a specified service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceAttribute.GetServiceAttributes(new GetServiceAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetGetServiceAttributes.Route53AutoNamingV20170314GetServiceAttributes,
    });
}
catch (ApiException<GetServiceAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceAttributesOperationRequest](src/AmazonCloudMap/Requests/ServiceAttribute/GetServiceAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetServiceAttributesError](src/AmazonCloudMap/Errors/GetServiceAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateServiceAttributes(UpdateServiceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a request to update a specified service to add service-level attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceAttribute.UpdateServiceAttributes(new UpdateServiceAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateServiceAttributes.Route53AutoNamingV20170314UpdateServiceAttributes,
    });
}
catch (ApiException<UpdateServiceAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceAttributesOperationRequest](src/AmazonCloudMap/Requests/ServiceAttribute/UpdateServiceAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceAttributesError](src/AmazonCloudMap/Errors/UpdateServiceAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Services

> Source: [Services](src/AmazonCloudMap/Api/Services.cs)

<details>
<summary><code>Task CreateService(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a service. This action defines the configuration for the following entities: For public and private DNS namespaces, one of the following combinations of DNS records in Amazon Route 53: A AAAA A and AAAA SRV CNAME Optionally, a health check After you create the service, you can submit a RegisterInstance request, and Cloud Map uses the values in the configuration to create the specified entities. For the current quota on the number of instances that you can register using the same namespace and using the same service, see Cloud Map quotas in the Cloud Map Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Services.CreateService(new CreateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudMapServicesApi.Route53AutoNamingV20170314CreateService,
    });
}
catch (ApiException<CreateServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceOperationRequest](src/AmazonCloudMap/Requests/Services/CreateServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[CreateServiceError](src/AmazonCloudMap/Errors/CreateServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteService(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified service and all associated service attributes. If the service still contains one or more registered instances, the request fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Services.DeleteService(new DeleteServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteService.Route53AutoNamingV20170314DeleteService,
    });
}
catch (ApiException<DeleteServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceOperationRequest](src/AmazonCloudMap/Requests/Services/DeleteServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceError](src/AmazonCloudMap/Errors/DeleteServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetService(GetServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the settings for a specified service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Services.GetService(new GetServiceOperationRequest
    {
        XAmzTarget = XAmzTargetGetService.Route53AutoNamingV20170314GetService,
    });
}
catch (ApiException<GetServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceOperationRequest](src/AmazonCloudMap/Requests/Services/GetServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[GetServiceError](src/AmazonCloudMap/Errors/GetServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServices(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists summary information for all the services that are associated with one or more namespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Services.ListServices(new ListServicesOperationRequest
    {
        XAmzTarget = XAmzTargetListServices.Route53AutoNamingV20170314ListServices,
    });
}
catch (ApiException<ListServicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServicesOperationRequest](src/AmazonCloudMap/Requests/Services/ListServicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[ListServicesError](src/AmazonCloudMap/Errors/ListServicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateService(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a request to perform the following operations: Update the TTL setting for existing DnsRecords configurations Add, update, or delete HealthCheckConfig for a specified service You can't add, update, or delete a HealthCheckCustomConfig configuration. For public and private DNS namespaces, note the following: If you omit any existing DnsRecords or HealthCheckConfig configurations from an UpdateService request, the configurations are deleted from the service. If you omit an existing HealthCheckCustomConfig configuration from an UpdateService request, the configuration isn't deleted from the service. You can't call UpdateService and update settings in the following scenarios: When the service is associated with an HTTP namespace When the service is associated with a shared namespace and contains instances that were registered by Amazon Web Services accounts other than the account making the UpdateService call When you update settings for a service, Cloud Map also updates the corresponding settings in all the records and health checks that were created by using the specified service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Services.UpdateService(new UpdateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateService.Route53AutoNamingV20170314UpdateService,
    });
}
catch (ApiException<UpdateServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceOperationRequest](src/AmazonCloudMap/Requests/Services/UpdateServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudMap/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceError](src/AmazonCloudMap/Errors/UpdateServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

