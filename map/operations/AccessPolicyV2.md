<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPolicyV2 — operations

Accessor: `client.AccessPolicyV2` · Source: `src/Aembit/Api/AccessPolicyV2.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccessPolicyV2

- **Signature**: `DeleteAccessPolicyV2(DeleteAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccessPolicyV2Error>> DeleteAccessPolicyV2AsResult(DeleteAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessPolicyV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessPolicyV2Request` | `src/Aembit/Requests/AccessPolicyV2/DeleteAccessPolicyV2Request.cs` |
| `DeleteAccessPolicyV2Error` | `src/Aembit/Errors/DeleteAccessPolicyV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPoliciesV2

- **Signature**: `GetAccessPoliciesV2(GetAccessPoliciesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`, `query` ← `Query`
- **Returns**: `GetPolicyDtoListDto`
- **Result**: `Task<ApiResult<GetPolicyDtoListDto, GetAccessPoliciesV2Error>> GetAccessPoliciesV2AsResult(GetAccessPoliciesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPoliciesV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPoliciesV2Request` | `src/Aembit/Requests/AccessPolicyV2/GetAccessPoliciesV2Request.cs` |
| `GetPolicyDtoListDto` | `src/Aembit/Models/GetPolicyDtoListDto.cs` |
| `GetAccessPoliciesV2Error` | `src/Aembit/Errors/GetAccessPoliciesV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicyByWorkloadsV2

- **Signature**: `GetAccessPolicyByWorkloadsV2(GetAccessPolicyByWorkloadsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientWorkloadId`, `ServerWorkloadId`
- **Returns**: `GetPolicyDto`
- **Result**: `Task<ApiResult<GetPolicyDto, GetAccessPolicyByWorkloadsV2Error>> GetAccessPolicyByWorkloadsV2AsResult(GetAccessPolicyByWorkloadsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPolicyByWorkloadsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyByWorkloadsV2Request` | `src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyByWorkloadsV2Request.cs` |
| `GetPolicyDto` | `src/Aembit/Models/GetPolicyDto.cs` |
| `GetAccessPolicyByWorkloadsV2Error` | `src/Aembit/Errors/GetAccessPolicyByWorkloadsV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicyCredentialMappingsV2

- **Signature**: `GetAccessPolicyCredentialMappingsV2(GetAccessPolicyCredentialMappingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PolicyNoteDtoListDto`
- **Result**: `Task<ApiResult<PolicyNoteDtoListDto, GetAccessPolicyCredentialMappingsV2Error>> GetAccessPolicyCredentialMappingsV2AsResult(GetAccessPolicyCredentialMappingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPolicyCredentialMappingsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyCredentialMappingsV2Request` | `src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyCredentialMappingsV2Request.cs` |
| `PolicyNoteDtoListDto` | `src/Aembit/Models/PolicyNoteDtoListDto.cs` |
| `GetAccessPolicyCredentialMappingsV2Error` | `src/Aembit/Errors/GetAccessPolicyCredentialMappingsV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicyNotesV2

- **Signature**: `GetAccessPolicyNotesV2(GetAccessPolicyNotesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PolicyNoteDtoListDto`
- **Result**: `Task<ApiResult<PolicyNoteDtoListDto, GetAccessPolicyNotesV2Error>> GetAccessPolicyNotesV2AsResult(GetAccessPolicyNotesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPolicyNotesV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyNotesV2Request` | `src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyNotesV2Request.cs` |
| `PolicyNoteDtoListDto` | `src/Aembit/Models/PolicyNoteDtoListDto.cs` |
| `GetAccessPolicyNotesV2Error` | `src/Aembit/Errors/GetAccessPolicyNotesV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicyV2

- **Signature**: `GetAccessPolicyV2(GetAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetPolicyDto`
- **Result**: `Task<ApiResult<GetPolicyDto, GetAccessPolicyV2Error>> GetAccessPolicyV2AsResult(GetAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPolicyV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyV2Request` | `src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyV2Request.cs` |
| `GetPolicyDto` | `src/Aembit/Models/GetPolicyDto.cs` |
| `GetAccessPolicyV2Error` | `src/Aembit/Errors/GetAccessPolicyV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchAccessPolicyV2

- **Signature**: `PatchAccessPolicyV2(PatchAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CreatePolicyDto`
- **Result**: `Task<ApiResult<CreatePolicyDto, PatchAccessPolicyV2Error>> PatchAccessPolicyV2AsResult(PatchAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchAccessPolicyV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAccessPolicyV2Request` | `src/Aembit/Requests/AccessPolicyV2/PatchAccessPolicyV2Request.cs` |
| `PatchPolicyV2Dto` | `src/Aembit/Models/PatchPolicyV2Dto.cs` |
| `CreatePolicyDto` | `src/Aembit/Models/CreatePolicyDto.cs` |
| `PatchAccessPolicyV2Error` | `src/Aembit/Errors/PatchAccessPolicyV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessPolicyNoteV2

- **Signature**: `PostAccessPolicyNoteV2(PostAccessPolicyNoteV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PostAccessPolicyNoteV2Error>> PostAccessPolicyNoteV2AsResult(PostAccessPolicyNoteV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostAccessPolicyNoteV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessPolicyNoteV2Request` | `src/Aembit/Requests/AccessPolicyV2/PostAccessPolicyNoteV2Request.cs` |
| `PolicyNoteDto` | `src/Aembit/Models/PolicyNoteDto.cs` |
| `PostAccessPolicyNoteV2Error` | `src/Aembit/Errors/PostAccessPolicyNoteV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessPolicyV2

- **Signature**: `PostAccessPolicyV2(PostAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePolicyDto`
- **Result**: `Task<ApiResult<CreatePolicyDto, PostAccessPolicyV2Error>> PostAccessPolicyV2AsResult(PostAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostAccessPolicyV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessPolicyV2Request` | `src/Aembit/Requests/AccessPolicyV2/PostAccessPolicyV2Request.cs` |
| `CreatePolicyDto` | `src/Aembit/Models/CreatePolicyDto.cs` |
| `PostAccessPolicyV2Error` | `src/Aembit/Errors/PostAccessPolicyV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutAccessPolicyV2

- **Signature**: `PutAccessPolicyV2(PutAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePolicyDto`
- **Result**: `Task<ApiResult<CreatePolicyDto, PutAccessPolicyV2Error>> PutAccessPolicyV2AsResult(PutAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccessPolicyV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccessPolicyV2Request` | `src/Aembit/Requests/AccessPolicyV2/PutAccessPolicyV2Request.cs` |
| `CreatePolicyDto` | `src/Aembit/Models/CreatePolicyDto.cs` |
| `PutAccessPolicyV2Error` | `src/Aembit/Errors/PutAccessPolicyV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

