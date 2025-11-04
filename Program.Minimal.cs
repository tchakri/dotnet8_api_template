using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
// Template replacement: EnableSwaggerFlag will be replaced with 'true' or 'false' at template instantiation.
// Use a quoted token so the replacement becomes a string literal regardless of casing (e.g. "True" or "true").
var enableSwagger = "EnableSwaggerFlag".ToLowerInvariant() == "true";
if (enableSwagger && builder.Environment.IsDevelopment())
{
  builder.Services.AddEndpointsApiExplorer();
  builder.Services.AddSwaggerGen(c =>
  {
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
      Title = "TodoAppNamespace API",
      Version = "v1",
      Contact = new Microsoft.OpenApi.Models.OpenApiContact
      {
        Name = "API Support",
        Email = "support@example.com"
      }
    });
  });
}
}

// Configure Kestrel to listen on HTTP:5000 and HTTPS:5001 by default for generated projects.
// HTTPS will use the development certificate when available.
builder.WebHost.ConfigureKestrel(options =>
{
  options.ListenLocalhost(5000);
  options.ListenLocalhost(5001, listenOptions => listenOptions.UseHttps());
});

var app = builder.Build();

// Redirect HTTP to HTTPS when possible.
app.UseHttpsRedirection();

if (enableSwagger && app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

string[] endpoints = (enableSwagger && app.Environment.IsDevelopment())
    ? new[] { "/WeatherForecast", "/swagger" }
    : new[] { "/WeatherForecast" };
app.MapGet("/", () => Results.Ok(new { Message = "Hello from Minimal API", Endpoints = endpoints }));

if (enableSwagger && app.Environment.IsDevelopment())
{
  app.Lifetime.ApplicationStarted.Register(() =>
  {
    try
    {
      var url = app.Urls.FirstOrDefault() ?? builder.Configuration["urls"] ?? "http://localhost:5000";
      var swaggerUrl = url.TrimEnd('/') + "/swagger/index.html";
      var psi = new ProcessStartInfo
      {
        FileName = swaggerUrl,
        UseShellExecute = true
      };
      Process.Start(psi);
    }
    catch
    {
    }
  });
}

app.Run();
