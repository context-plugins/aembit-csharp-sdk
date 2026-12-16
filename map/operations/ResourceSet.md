<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourceSet — operations

Accessor: `client.ResourceSet` · Source: `src/Aembit/Api/ResourceSet.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourceSetIntegration

- **Signature**: `DeleteResourceSetIntegration(DeleteResourceSetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResourceSetIntegrationError>> DeleteResourceSetIntegrationAsResult(DeleteResourceSetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourceSetIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourceSetIntegrationRequest` | `src/Aembit/Requests/ResourceSet/DeleteResourceSetIntegrationRequest.cs` |
| `DeleteResourceSetIntegrationError` | `src/Aembit/Errors/DeleteResourceSetIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetResourceSet

- **Signature**: `GetResourceSet(GetResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ResourceSetDto`
- **Result**: `Task<ApiResult<ResourceSetDto, GetResourceSetError>> GetResourceSetAsResult(GetResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceSetRequest` | `src/Aembit/Requests/ResourceSet/GetResourceSetRequest.cs` |
| `ResourceSetDto` | `src/Aembit/Models/ResourceSetDto.cs` |
| `GetResourceSetError` | `src/Aembit/Errors/GetResourceSetError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetResourceSets

- **Signature**: `GetResourceSets(GetResourceSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `ResourceSetDtoListDto`
- **Result**: `Task<ApiResult<ResourceSetDtoListDto, GetResourceSetsError>> GetResourceSetsAsResult(GetResourceSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceSetsRequest` | `src/Aembit/Requests/ResourceSet/GetResourceSetsRequest.cs` |
| `ResourceSetDtoListDto` | `src/Aembit/Models/ResourceSetDtoListDto.cs` |
| `GetResourceSetsError` | `src/Aembit/Errors/GetResourceSetsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchResourceSet

- **Signature**: `PatchResourceSet(PatchResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ResourceSetDto`
- **Result**: `Task<ApiResult<ResourceSetDto, PatchResourceSetError>> PatchResourceSetAsResult(PatchResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchResourceSetRequest` | `src/Aembit/Requests/ResourceSet/PatchResourceSetRequest.cs` |
| `ResourceSetPatchDto` | `src/Aembit/Models/ResourceSetPatchDto.cs` |
| `ResourceSetDto` | `src/Aembit/Models/ResourceSetDto.cs` |
| `PatchResourceSetError` | `src/Aembit/Errors/PatchResourceSetError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostResourceSet

- **Signature**: `PostResourceSet(PostResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResourceSetDto`
- **Result**: `Task<ApiResult<ResourceSetDto, PostResourceSetError>> PostResourceSetAsResult(PostResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostResourceSetRequest` | `src/Aembit/Requests/ResourceSet/PostResourceSetRequest.cs` |
| `ResourceSetDto` | `src/Aembit/Models/ResourceSetDto.cs` |
| `PostResourceSetError` | `src/Aembit/Errors/PostResourceSetError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutResourceSet

- **Signature**: `PutResourceSet(PutResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResourceSetDto`
- **Result**: `Task<ApiResult<ResourceSetDto, PutResourceSetError>> PutResourceSetAsResult(PutResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourceSetRequest` | `src/Aembit/Requests/ResourceSet/PutResourceSetRequest.cs` |
| `ResourceSetDto` | `src/Aembit/Models/ResourceSetDto.cs` |
| `PutResourceSetError` | `src/Aembit/Errors/PutResourceSetError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

