using EmailService;
using EmailService.Consumers;
using EmailService.Services;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService("EmailService"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(options =>
            {
                options.Endpoint =
                    new Uri("http://localhost:4317");
            });
    });


builder.Services.AddSingleton<BookingCreatedConsumer>();
builder.Services.AddSingleton<IEmailSender, EmailSender>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
