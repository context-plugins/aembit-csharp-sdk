using System;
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
using Aembit.Requests.StandaloneCertificateAuthority;

namespace Aembit.Api;

public sealed class StandaloneCertificateAuthority
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal StandaloneCertificateAuthority(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteStandaloneCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task DeleteStandaloneCertificateAuthority(DeleteStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteStandaloneCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Delete a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteStandaloneCertificateAuthorityError>> DeleteStandaloneCertificateAuthorityAsResult(DeleteStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Standalone Certificate Authorities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StandaloneCertificateResponseDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStandaloneCertificateAuthoritiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Standalone Certificate Authorities.
    /// </remarks>
    public Task<StandaloneCertificateResponseDtoListDto> GetStandaloneCertificateAuthorities(GetStandaloneCertificateAuthoritiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StandaloneCertificateResponseDtoListDto>(),
            GetStandaloneCertificateAuthoritiesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Standalone Certificate Authorities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StandaloneCertificateResponseDtoListDto"/> of <see cref="GetStandaloneCertificateAuthoritiesError"/> instance.</returns>
    /// <remarks>
    /// Get a page of Standalone Certificate Authorities.
    /// </remarks>
    public Task<ApiResult<StandaloneCertificateResponseDtoListDto, GetStandaloneCertificateAuthoritiesError>> GetStandaloneCertificateAuthoritiesAsResult(GetStandaloneCertificateAuthoritiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StandaloneCertificateResponseDtoListDto>(),
            GetStandaloneCertificateAuthoritiesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StandaloneCertificateResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStandaloneCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task<StandaloneCertificateResponseDto> GetStandaloneCertificateAuthority(GetStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            GetStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StandaloneCertificateResponseDto"/> of <see cref="GetStandaloneCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Get a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task<ApiResult<StandaloneCertificateResponseDto, GetStandaloneCertificateAuthorityError>> GetStandaloneCertificateAuthorityAsResult(GetStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            GetStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StandaloneCertificateResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchStandaloneCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task<StandaloneCertificateResponseDto> PatchStandaloneCertificateAuthority(PatchStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PatchStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StandaloneCertificateResponseDto"/> of <see cref="PatchStandaloneCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Patch a Standalone Certificate Authority identified by its ID.
    /// </remarks>
    public Task<ApiResult<StandaloneCertificateResponseDto, PatchStandaloneCertificateAuthorityError>> PatchStandaloneCertificateAuthorityAsResult(PatchStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PatchStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StandaloneCertificateResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostStandaloneCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Standalone Certificate Authority.
    /// </remarks>
    public Task<StandaloneCertificateResponseDto> PostStandaloneCertificateAuthority(PostStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PostStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StandaloneCertificateResponseDto"/> of <see cref="PostStandaloneCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Create a Standalone Certificate Authority.
    /// </remarks>
    public Task<ApiResult<StandaloneCertificateResponseDto, PostStandaloneCertificateAuthorityError>> PostStandaloneCertificateAuthorityAsResult(PostStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PostStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StandaloneCertificateResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutStandaloneCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Standalone Certificate Authority.
    /// </remarks>
    public Task<StandaloneCertificateResponseDto> PutStandaloneCertificateAuthority(PutStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PutStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Standalone Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StandaloneCertificateResponseDto"/> of <see cref="PutStandaloneCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Update a Standalone Certificate Authority.
    /// </remarks>
    public Task<ApiResult<StandaloneCertificateResponseDto, PutStandaloneCertificateAuthorityError>> PutStandaloneCertificateAuthorityAsResult(PutStandaloneCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/certificate-authorities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StandaloneCertificateResponseDto>(),
            PutStandaloneCertificateAuthorityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
