using RefitExample.Api.Extensions;
using RefitExample.Api.Client.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register "Practice What you Preach" Api implementation
builder.Services.RegisterItemsApi();

var app = builder.Build();
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});

app.UseHttpsRedirection();

app.AddHealthEndpoints();
app.AddItemsEndpoints();

app.Run();