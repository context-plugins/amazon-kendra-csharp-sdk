using System.Net.Http;
using AmazonKendra.Api;
using AmazonKendra.Core;
using AmazonKendra.Core.Configuration;
using AmazonKendra.Core.Logging;
using AmazonKendra.Core.Models;

namespace AmazonKendra;

/// <summary>
/// Generated from AWS's published Smithy model for AWSKendraFrontendService. 5 operation(s).
/// </summary>
public sealed class AmazonKendraClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonKendraClient(HttpClient httpClient, AmazonKendraClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonKendraClient/2019-02-03 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-02-03"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_KENDRA_LOG"),
            "AmazonKendraClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessControlConfiguration AccessControlConfiguration =>
        field ??= new AccessControlConfiguration(_rawClient, _server, _auth);

    public DataSourceSyncJobApi DataSourceSyncJobApi => field ??= new DataSourceSyncJobApi(_rawClient, _server, _auth);

    public DataSources DataSources => field ??= new DataSources(_rawClient, _server, _auth);

    public Documents Documents => field ??= new Documents(_rawClient, _server, _auth);

    public Experience Experience => field ??= new Experience(_rawClient, _server, _auth);

    public Faqs Faqs => field ??= new Faqs(_rawClient, _server, _auth);

    public FeaturedResultsSetApi FeaturedResultsSetApi =>
        field ??= new FeaturedResultsSetApi(_rawClient, _server, _auth);

    public Indexes Indexes => field ??= new Indexes(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PrincipalMapping PrincipalMapping => field ??= new PrincipalMapping(_rawClient, _server, _auth);

    public Queries Queries => field ??= new Queries(_rawClient, _server, _auth);

    public QuerySuggestions QuerySuggestions => field ??= new QuerySuggestions(_rawClient, _server, _auth);

    public QuerySuggestionsBlockList QuerySuggestionsBlockList =>
        field ??= new QuerySuggestionsBlockList(_rawClient, _server, _auth);

    public RescoreExecutionPlan RescoreExecutionPlan => field ??= new RescoreExecutionPlan(_rawClient, _server, _auth);

    public Thesaurus Thesaurus => field ??= new Thesaurus(_rawClient, _server, _auth);
}
