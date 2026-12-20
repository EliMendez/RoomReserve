using Microsoft.EntityFrameworkCore;
using ReportingService.API.Consumers;
using ReportingService.API.Worker;
using ReportingService.Application.Features.CreateBooking;
using ReportingService.Application.Interfaces.Repository;
using ReportingService.Infrastructure.Data;
using ReportingService.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// ============================
// Application
// ============================

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(CreateBookingCommand).Assembly);
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// Consumer
builder.Services.AddScoped<BookingCreatedConsumer>();
builder.Services.AddScoped<PaymentProcessedConsumer>();

// Worker
builder.Services.AddHostedService<Worker>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
