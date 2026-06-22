using Makers.Api.Common.Extensions;
using Makers.Api.Common.Middleware;
using Makers.Api.Common.Transformers;
using Makers.Api.Loans.Application;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddApplicationPart(typeof(Program).Assembly);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<OpenApiSecurityTransformer>();
});

builder.Services.AddLoansApplication(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddJwtAuthenticationBase(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Loans Manager API")
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseGlobalExceptionHandling();
app.UseHttpsRedirection();
app.UseCors(CorsExtensions.AllowFrontendPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
