using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonKendra.Core;
using AmazonKendra.Core.Exceptions;
using AmazonKendra.Core.Models;
using AmazonKendra.Core.Request;
using AmazonKendra.Core.Response;
using AmazonKendra.Errors;
using AmazonKendra.Requests.QuerySuggestions;

namespace AmazonKendra.Api;

public sealed class QuerySuggestions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal QuerySuggestions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Query Suggestions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetQuerySuggestionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches the queries that are suggested to your users. GetQuerySuggestions is currently not supported in the Amazon Web Services GovCloud (US-West) region.
    /// </remarks>
    public Task GetQuerySuggestions(GetQuerySuggestionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#GetQuerySuggestions"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetQuerySuggestionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
