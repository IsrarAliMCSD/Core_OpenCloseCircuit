using Microsoft.Extensions.Http.Resilience;
//using Microsoft.Extensions.Resilience.Fallback;  // may be needed
using Polly;
using Polly.Fallback;
using System.Net.Http;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

////Register HttpClient with Circuit Breaker
//builder.Services.AddHttpClient("ExternalApi")
//    .AddResilienceHandler("cb-pipeline", pipeline =>
//    {
//        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
//                                   {
//                                       FailureRatio = 0.5, // if 50% requests fail
//                                       MinimumThroughput = 3, // minimum 3 calls required before circuit evaluation
//                                       SamplingDuration = TimeSpan.FromSeconds(10),
//                                       BreakDuration = TimeSpan.FromSeconds(10) // stay OPEN for 10 sec
//                                   });
//    });

builder.Services.AddHttpClient("ExternalApi")
    .AddResilienceHandler("resilience-pipeline", pipeline =>
    {
        pipeline.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            UseJitter = true,
            Delay = TimeSpan.FromSeconds(2)
        });

        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            MinimumThroughput = 3,
            SamplingDuration = TimeSpan.FromSeconds(10),
            BreakDuration = TimeSpan.FromSeconds(10)
        });

        pipeline.AddFallback(new FallbackStrategyOptions<HttpResponseMessage>
        {
            ShouldHandle = args => ValueTask.FromResult(true),
            FallbackAction = args =>
            {
                var fallbackResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("Fallback: External API currently unavailable.")
                };
                return ValueTask.FromResult(Outcome.FromResult(fallbackResponse));
            }
        });
    });


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
