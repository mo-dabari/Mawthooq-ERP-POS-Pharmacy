using Mawthooq.Infrastructure.AdoNet.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Math.Ceiling(4.1));

app.Run();
