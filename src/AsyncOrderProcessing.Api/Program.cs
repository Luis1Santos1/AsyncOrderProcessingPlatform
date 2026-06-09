using AsyncOrderProcessing.Api.Endpoints;
using AsyncOrderProcessing.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        app = "AsyncOrderProcessingPlatform",
        status = "running",
        timestamp = DateTime.UtcNow
    });
})
.WithTags("Health");

app.MapCustomerEndpoints();
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.Run();