namespace Movies.Client.Extensions;

/// <summary>
/// Provides extension methods for registering application services,
/// MVC controllers, and resilient HttpClients.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the EF Core DbContext for the Movies client application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MoviesClientContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("MoviesClientContext")
                ?? throw new InvalidOperationException("Connection string 'MoviesClientContext' not found.")));

        return services;
    }

    /// <summary>
    /// Registers MVC controllers with views.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddMvcControllers(this IServiceCollection services)
    {
        services.AddControllersWithViews();
        return services;
    }

    /// <summary>
    /// Registers an HttpClient with retry and circuit breaker policies.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <param name="clientName">The name of the HttpClient.</param>
    /// <param name="baseUrlConfigKey">The configuration key that contains the base URL.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddResilientHttpClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string clientName,
        string baseUrlConfigKey)
    {
        var baseUrl = configuration[baseUrlConfigKey]
                      ?? throw new InvalidOperationException($"Missing configuration for {baseUrlConfigKey}");

        ConfigureHttpClient(services, clientName, baseUrl);
        return services;
    }

    /// <summary>
    /// Registers an HttpClient with retry, circuit breaker policies,
    /// and an additional delegating handler.
    /// </summary>
    /// <typeparam name="THandler">The type of <see cref="DelegatingHandler"/> to add.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <param name="clientName">The name of the HttpClient.</param>
    /// <param name="baseUrlConfigKey">The configuration key that contains the base URL.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddResilientHttpClient<THandler>(
        this IServiceCollection services,
        IConfiguration configuration,
        string clientName,
        string baseUrlConfigKey)
        where THandler : DelegatingHandler
    {
        var baseUrl = configuration[baseUrlConfigKey]
                      ?? throw new InvalidOperationException($"Missing configuration for {baseUrlConfigKey}");

        ConfigureHttpClient(services, clientName, baseUrl)
            .AddHttpMessageHandler<THandler>();

        return services;
    }

    /// <summary>
    /// Configures a named HttpClient with resilience policies.
    /// </summary>
    private static IHttpClientBuilder ConfigureHttpClient(IServiceCollection services, string clientName, string baseUrl)
    {
        var builder = services.AddHttpClient(clientName, client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        builder.AddResilienceHandler("custom-pipeline", pipeline =>
        {
            AddRetryPolicy(pipeline);
            AddCircuitBreakerPolicy(pipeline);
        });

        return builder;
    }

    /// <summary>
    /// Configures the retry policy for the resilience pipeline.
    /// </summary>
    private static void AddRetryPolicy(ResiliencePipelineBuilder<HttpResponseMessage> pipeline)
    {
        pipeline.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
        {
            MaxRetryAttempts = 3,
            BackoffType = DelayBackoffType.Exponential,
            Delay = TimeSpan.FromSeconds(2),
            ShouldHandle = args => ValueTask.FromResult(
                args.Outcome.Result?.IsSuccessStatusCode == false || args.Outcome.Exception != null)
        });
    }

    /// <summary>
    /// Configures the circuit breaker policy for the resilience pipeline.
    /// </summary>
    private static void AddCircuitBreakerPolicy(ResiliencePipelineBuilder<HttpResponseMessage> pipeline)
    {
        pipeline.AddCircuitBreaker(new CircuitBreakerStrategyOptions<HttpResponseMessage>
        {
            FailureRatio = 0.5,
            MinimumThroughput = 5,
            BreakDuration = TimeSpan.FromSeconds(30),
            ShouldHandle = args => ValueTask.FromResult(
                args.Outcome.Result?.IsSuccessStatusCode == false || args.Outcome.Exception != null)
        });
    }
}
