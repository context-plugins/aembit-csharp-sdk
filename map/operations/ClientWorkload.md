<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientWorkload — operations

Accessor: `client.ClientWorkload` · Source: `src/Aembit/Api/ClientWorkload.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteClientWorkload

- **Signature**: `DeleteClientWorkload(DeleteClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteClientWorkloadError>> DeleteClientWorkloadAsResult(DeleteClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClientWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClientWorkloadRequest` | `src/Aembit/Requests/ClientWorkload/DeleteClientWorkloadRequest.cs` |
| `DeleteClientWorkloadError` | `src/Aembit/Errors/DeleteClientWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetClientIdentifiers

- **Signature**: `GetClientIdentifiers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ClientIdentifierExternalDto>`
- **Result**: `Task<ApiResult<IReadOnlyList<ClientIdentifierExternalDto>, GetClientIdentifiersError>> GetClientIdentifiersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClientIdentifiersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClientIdentifierExternalDto` | `src/Aembit/Models/ClientIdentifierExternalDto.cs` |
| `GetClientIdentifiersError` | `src/Aembit/Errors/GetClientIdentifiersError.cs` |

### GetClientWorkload

- **Signature**: `GetClientWorkload(GetClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ClientWorkloadExternalDto`
- **Result**: `Task<ApiResult<ClientWorkloadExternalDto, GetClientWorkloadError>> GetClientWorkloadAsResult(GetClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClientWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClientWorkloadRequest` | `src/Aembit/Requests/ClientWorkload/GetClientWorkloadRequest.cs` |
| `ClientWorkloadExternalDto` | `src/Aembit/Models/ClientWorkloadExternalDto.cs` |
| `GetClientWorkloadError` | `src/Aembit/Errors/GetClientWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetClientWorkloads

- **Signature**: `GetClientWorkloads(GetClientWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `ClientWorkloadListDto`
- **Result**: `Task<ApiResult<ClientWorkloadListDto, GetClientWorkloadsError>> GetClientWorkloadsAsResult(GetClientWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClientWorkloadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClientWorkloadsRequest` | `src/Aembit/Requests/ClientWorkload/GetClientWorkloadsRequest.cs` |
| `ClientWorkloadListDto` | `src/Aembit/Models/ClientWorkloadListDto.cs` |
| `GetClientWorkloadsError` | `src/Aembit/Errors/GetClientWorkloadsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchClientWorkload

- **Signature**: `PatchClientWorkload(PatchClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ClientWorkloadExternalDto`
- **Result**: `Task<ApiResult<ClientWorkloadExternalDto, PatchClientWorkloadError>> PatchClientWorkloadAsResult(PatchClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchClientWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchClientWorkloadRequest` | `src/Aembit/Requests/ClientWorkload/PatchClientWorkloadRequest.cs` |
| `ClientWorkloadPatchDto` | `src/Aembit/Models/ClientWorkloadPatchDto.cs` |
| `ClientWorkloadExternalDto` | `src/Aembit/Models/ClientWorkloadExternalDto.cs` |
| `PatchClientWorkloadError` | `src/Aembit/Errors/PatchClientWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostClientWorkload

- **Signature**: `PostClientWorkload(PostClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ClientWorkloadExternalDto`
- **Result**: `Task<ApiResult<ClientWorkloadExternalDto, PostClientWorkloadError>> PostClientWorkloadAsResult(PostClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostClientWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostClientWorkloadRequest` | `src/Aembit/Requests/ClientWorkload/PostClientWorkloadRequest.cs` |
| `ClientWorkloadExternalDto` | `src/Aembit/Models/ClientWorkloadExternalDto.cs` |
| `PostClientWorkloadError` | `src/Aembit/Errors/PostClientWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutClientWorkload

- **Signature**: `PutClientWorkload(PutClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ClientWorkloadExternalDto`
- **Result**: `Task<ApiResult<ClientWorkloadExternalDto, PutClientWorkloadError>> PutClientWorkloadAsResult(PutClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutClientWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutClientWorkloadRequest` | `src/Aembit/Requests/ClientWorkload/PutClientWorkloadRequest.cs` |
| `ClientWorkloadExternalDto` | `src/Aembit/Models/ClientWorkloadExternalDto.cs` |
| `PutClientWorkloadError` | `src/Aembit/Errors/PutClientWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

