using Mawthooq.Application.DependencyInjection;
using Mawthooq.Infrastructure.AdoNet.DependencyInjection;
using Mawthooq.Presentation.Shared.Errors;
using Mawthooq.Presentation.Shared.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.ConfigureMawthooqJson());

builder.Services.AddMawthooqErrorHandling();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

public partial class Program { }
