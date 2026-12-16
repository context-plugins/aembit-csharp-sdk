using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aembit.Core;
using Aembit.Core.Authentication;
using Aembit.Core.Exceptions;
using Aembit.Core.Models;
using Aembit.Core.Request;
using Aembit.Core.Response;
using Aembit.Errors;
using Aembit.Models;
using Aembit.Requests.ClientWorkload;

namespace Aembit.Api;

public sealed class ClientWorkload
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal ClientWorkload(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClientWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Client Workload identified by its ID.
    /// </remarks>
    public Task DeleteClientWorkload(DeleteClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteClientWorkloadError"/> instance.</returns>
    /// <remarks>
    /// Delete a Client Workload identified by its ID.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteClientWorkloadError>> DeleteClientWorkloadAsResult(DeleteClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Client Identifier List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ClientIdentifierExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClientIdentifiersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get list of client identifier objects
    /// </remarks>
    public Task<IReadOnlyList<ClientIdentifierExternalDto>> GetClientIdentifiers(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads/identifiers"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ClientIdentifierExternalDto>>(),
            GetClientIdentifiersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Client Identifier List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ClientIdentifierExternalDto"/> of <see cref="GetClientIdentifiersError"/> instance.</returns>
    /// <remarks>
    /// Get list of client identifier objects
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ClientIdentifierExternalDto>, GetClientIdentifiersError>> GetClientIdentifiersAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads/identifiers"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ClientIdentifierExternalDto>>(),
            GetClientIdentifiersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClientWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Client Workload identified by its ID.
    /// </remarks>
    public Task<ClientWorkloadExternalDto> GetClientWorkload(GetClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            GetClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientWorkloadExternalDto"/> of <see cref="GetClientWorkloadError"/> instance.</returns>
    /// <remarks>
    /// Get a Client Workload identified by its ID.
    /// </remarks>
    public Task<ApiResult<ClientWorkloadExternalDto, GetClientWorkloadError>> GetClientWorkloadAsResult(GetClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            GetClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Client Workloads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientWorkloadListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClientWorkloadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Client Workloads.
    /// </remarks>
    public Task<ClientWorkloadListDto> GetClientWorkloads(GetClientWorkloadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientWorkloadListDto>(),
            GetClientWorkloadsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Client Workloads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientWorkloadListDto"/> of <see cref="GetClientWorkloadsError"/> instance.</returns>
    /// <remarks>
    /// Get a page of Client Workloads.
    /// </remarks>
    public Task<ApiResult<ClientWorkloadListDto, GetClientWorkloadsError>> GetClientWorkloadsAsResult(GetClientWorkloadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientWorkloadListDto>(),
            GetClientWorkloadsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchClientWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Client Workload.
    /// </remarks>
    public Task<ClientWorkloadExternalDto> PatchClientWorkload(PatchClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PatchClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientWorkloadExternalDto"/> of <see cref="PatchClientWorkloadError"/> instance.</returns>
    /// <remarks>
    /// Patch a Client Workload.
    /// </remarks>
    public Task<ApiResult<ClientWorkloadExternalDto, PatchClientWorkloadError>> PatchClientWorkloadAsResult(PatchClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PatchClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostClientWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Client Workload.
    /// </remarks>
    public Task<ClientWorkloadExternalDto> PostClientWorkload(PostClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PostClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientWorkloadExternalDto"/> of <see cref="PostClientWorkloadError"/> instance.</returns>
    /// <remarks>
    /// Create a Client Workload.
    /// </remarks>
    public Task<ApiResult<ClientWorkloadExternalDto, PostClientWorkloadError>> PostClientWorkloadAsResult(PostClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PostClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutClientWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Client Workload.
    /// </remarks>
    public Task<ClientWorkloadExternalDto> PutClientWorkload(PutClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/client-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PutClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientWorkloadExternalDto"/> of <see cref="PutClientWorkloadError"/> instance.</returns>
    /// <remarks>
    /// Update a Client Workload.
    /// </remarks>
    public Task<ApiResult<ClientWorkloadExternalDto, PutClientWorkloadError>> PutClientWorkloadAsResult(PutClientWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/client-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientWorkloadExternalDto>(),
            PutClientWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
