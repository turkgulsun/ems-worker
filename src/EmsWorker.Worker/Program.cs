using EmsWorker.Application.Handlers;
using EmsWorker.Infrastructure.Config;
using EmsWorker.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Add Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Add Handler
builder.Services.AddScoped<ProcessOutboxMessageHandler>();

// Add Worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
