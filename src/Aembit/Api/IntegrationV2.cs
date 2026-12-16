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
using Aembit.Requests.IntegrationV2;

namespace Aembit.Api;

public sealed class IntegrationV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal IntegrationV2(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIntegration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an Integration as identified by its ID.
    /// </remarks>
    public Task DeleteIntegration2(DeleteIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteIntegration2Error"/> instance.</returns>
    /// <remarks>
    /// Delete an Integration as identified by its ID.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteIntegration2Error>> DeleteIntegration2AsResult(DeleteIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2IntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIntegration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an Integration.
    /// </remarks>
    public Task<ApiV2IntegrationsResponse> GetIntegration2(GetIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            GetIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV2IntegrationsResponse"/> of <see cref="GetIntegration2Error"/> instance.</returns>
    /// <remarks>
    /// Get an Integration.
    /// </remarks>
    public Task<ApiResult<ApiV2IntegrationsResponse, GetIntegration2Error>> GetIntegration2AsResult(GetIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            GetIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IntegrationV2DtoIntegrationListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIntegrations2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Integrations.
    /// </remarks>
    public Task<IntegrationV2DtoIntegrationListDto> GetIntegrations2(GetIntegrations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IntegrationV2DtoIntegrationListDto>(),
            GetIntegrations2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IntegrationV2DtoIntegrationListDto"/> of <see cref="GetIntegrations2Error"/> instance.</returns>
    /// <remarks>
    /// Get a page of Integrations.
    /// </remarks>
    public Task<ApiResult<IntegrationV2DtoIntegrationListDto, GetIntegrations2Error>> GetIntegrations2AsResult(GetIntegrations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IntegrationV2DtoIntegrationListDto>(),
            GetIntegrations2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2IntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchIntegration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch an Integration as identified by its ID.
    /// </remarks>
    public Task<ApiV2IntegrationsResponse> PatchIntegration2(PatchIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PatchIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV2IntegrationsResponse"/> of <see cref="PatchIntegration2Error"/> instance.</returns>
    /// <remarks>
    /// Patch an Integration as identified by its ID.
    /// </remarks>
    public Task<ApiResult<ApiV2IntegrationsResponse, PatchIntegration2Error>> PatchIntegration2AsResult(PatchIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PatchIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2IntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostIntegration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Integration.
    /// </remarks>
    public Task<ApiV2IntegrationsResponse> PostIntegration2(PostIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PostIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV2IntegrationsResponse"/> of <see cref="PostIntegration2Error"/> instance.</returns>
    /// <remarks>
    /// Create an Integration.
    /// </remarks>
    public Task<ApiResult<ApiV2IntegrationsResponse, PostIntegration2Error>> PostIntegration2AsResult(PostIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PostIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2IntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutIntegration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Integration.
    /// </remarks>
    public Task<ApiV2IntegrationsResponse> PutIntegration2(PutIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/integrations"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PutIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiV2IntegrationsResponse"/> of <see cref="PutIntegration2Error"/> instance.</returns>
    /// <remarks>
    /// Update an Integration.
    /// </remarks>
    public Task<ApiResult<ApiV2IntegrationsResponse, PutIntegration2Error>> PutIntegration2AsResult(PutIntegration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/integrations"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2IntegrationsResponse>(),
            PutIntegration2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
