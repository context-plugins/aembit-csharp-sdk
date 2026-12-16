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
using Aembit.Models.AnyOf;
using Aembit.Requests.LogStreamApi;

namespace Aembit.Api;

public sealed class LogStreamApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal LogStreamApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLogStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Log Stream identified by its ID.
    /// </remarks>
    public Task DeleteLogStream(DeleteLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteLogStreamError"/> instance.</returns>
    /// <remarks>
    /// Delete a Log Stream identified by its ID.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteLogStreamError>> DeleteLogStreamAsResult(DeleteLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LogStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLogStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Log Stream identified by its ID.
    /// </remarks>
    public Task<ApiV1LogStreamsResponse> GetLogStream(GetLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            GetLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV1LogStreamsResponse"/> of <see cref="GetLogStreamError"/> instance.</returns>
    /// <remarks>
    /// Get a Log Stream identified by its ID.
    /// </remarks>
    public Task<ApiResult<ApiV1LogStreamsResponse, GetLogStreamError>> GetLogStreamAsResult(GetLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            GetLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Log Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LogStreamListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLogStreamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Log Streams.
    /// </remarks>
    public Task<LogStreamListDto> GetLogStreams(GetLogStreamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LogStreamListDto>(),
            GetLogStreamsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Log Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LogStreamListDto"/> of <see cref="GetLogStreamsError"/> instance.</returns>
    /// <remarks>
    /// Get a page of Log Streams.
    /// </remarks>
    public Task<ApiResult<LogStreamListDto, GetLogStreamsError>> GetLogStreamsAsResult(GetLogStreamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LogStreamListDto>(),
            GetLogStreamsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LogStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchLogStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Log Stream identified by its ID.
    /// </remarks>
    public Task<ApiV1LogStreamsResponse> PatchLogStream(PatchLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PatchLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV1LogStreamsResponse"/> of <see cref="PatchLogStreamError"/> instance.</returns>
    /// <remarks>
    /// Patch a Log Stream identified by its ID.
    /// </remarks>
    public Task<ApiResult<ApiV1LogStreamsResponse, PatchLogStreamError>> PatchLogStreamAsResult(PatchLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PatchLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LogStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostLogStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Log Stream.
    /// </remarks>
    public Task<ApiV1LogStreamsResponse> PostLogStream(PostLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PostLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV1LogStreamsResponse"/> of <see cref="PostLogStreamError"/> instance.</returns>
    /// <remarks>
    /// Create a Log Stream.
    /// </remarks>
    public Task<ApiResult<ApiV1LogStreamsResponse, PostLogStreamError>> PostLogStreamAsResult(PostLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PostLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LogStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutLogStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Log Stream.
    /// </remarks>
    public Task<ApiV1LogStreamsResponse> PutLogStream(PutLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/log-streams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PutLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Log Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV1LogStreamsResponse"/> of <see cref="PutLogStreamError"/> instance.</returns>
    /// <remarks>
    /// Update a Log Stream.
    /// </remarks>
    public Task<ApiResult<ApiV1LogStreamsResponse, PutLogStreamError>> PutLogStreamAsResult(PutLogStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v1/log-streams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1LogStreamsResponse>(),
            PutLogStreamError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
