using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

 builder.Configuration
      .SetBasePath(builder.Environment.ContentRootPath)
      .AddOcelot()
      .AddJsonFile($"ocelot.{builder.Environment.EnvironmentName}.json");;

 builder.Services.AddOcelot();     
      
var app = builder.Build();

await app.UseOcelot();
await app.RunAsync();