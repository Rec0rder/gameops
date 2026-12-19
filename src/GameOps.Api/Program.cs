using System.Diagnostics;

using GameOps.Api.Logging;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    await next(context);
    long elapsed = stopwatch.ElapsedMilliseconds;

    app.Logger.LogRequestProcessed(context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsed);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "GameOps API v1"));
}

app.MapControllers();

app.Run();