using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Use Newtonsoft-based JSON support so JsonPatchDocument is available for PATCH endpoints
builder.Services.AddControllers().AddNewtonsoftJson();
// Register Swagger services (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Serve Swagger JSON and the Swagger UI in all environments so the API
// can be tested locally without depending on the ASPNETCORE_ENVIRONMENT value.
// If you only want Swagger in Development, keep these calls inside the
// app.Environment.IsDevelopment() check instead.
// Serve the Swagger UI at the app root (https://localhost:{PORT}/) by
// setting RoutePrefix = string.Empty. Change this if you prefer '/swagger'.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Expose Program class for integration tests (WebApplicationFactory)
public partial class Program { }
