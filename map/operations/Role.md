<!-- Generated file — do not edit; regenerated with the SDK. -->

# Role — operations

Accessor: `client.Role` · Source: `src/Aembit/Api/Role.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRole

- **Signature**: `DeleteRole(DeleteRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRoleError>> DeleteRoleAsResult(DeleteRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoleRequest` | `src/Aembit/Requests/Role/DeleteRoleRequest.cs` |
| `DeleteRoleError` | `src/Aembit/Errors/DeleteRoleError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetRole

- **Signature**: `GetRole(GetRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RoleDto`
- **Result**: `Task<ApiResult<RoleDto, GetRoleError>> GetRoleAsResult(GetRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoleRequest` | `src/Aembit/Requests/Role/GetRoleRequest.cs` |
| `RoleDto` | `src/Aembit/Models/RoleDto.cs` |
| `GetRoleError` | `src/Aembit/Errors/GetRoleError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetRoles

- **Signature**: `GetRoles(GetRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `RoleListDto`
- **Result**: `Task<ApiResult<RoleListDto, GetRolesError>> GetRolesAsResult(GetRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRolesRequest` | `src/Aembit/Requests/Role/GetRolesRequest.cs` |
| `RoleListDto` | `src/Aembit/Models/RoleListDto.cs` |
| `GetRolesError` | `src/Aembit/Errors/GetRolesError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchRole

- **Signature**: `PatchRole(PatchRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PatchRoleError>> PatchRoleAsResult(PatchRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchRoleRequest` | `src/Aembit/Requests/Role/PatchRoleRequest.cs` |
| `RolePatchDto` | `src/Aembit/Models/RolePatchDto.cs` |
| `PatchRoleError` | `src/Aembit/Errors/PatchRoleError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostRole

- **Signature**: `PostRole(PostRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RoleDto`
- **Result**: `Task<ApiResult<RoleDto, PostRoleError>> PostRoleAsResult(PostRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostRoleRequest` | `src/Aembit/Requests/Role/PostRoleRequest.cs` |
| `RoleDto` | `src/Aembit/Models/RoleDto.cs` |
| `PostRoleError` | `src/Aembit/Errors/PostRoleError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutRole

- **Signature**: `PutRole(PutRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RoleDto`
- **Result**: `Task<ApiResult<RoleDto, PutRoleError>> PutRoleAsResult(PutRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRoleRequest` | `src/Aembit/Requests/Role/PutRoleRequest.cs` |
| `RoleDto` | `src/Aembit/Models/RoleDto.cs` |
| `PutRoleError` | `src/Aembit/Errors/PutRoleError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

