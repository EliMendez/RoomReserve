using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ReportingService.API.Consumers;
using RoomReserve.Contracts.Bookings;
using RoomReserve.Contracts.Payments;
using System.Text;
using System.Text.Json;

namespace ReportingService.API.Worker
{
    public class Worker : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory
        ){
            _configuration = configuration;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:HostName"]!,
                Port = int.Parse(_configuration["RabbitMQ:Port"]!),
                UserName = _configuration["RabbitMQ:UserName"]!,
                Password = _configuration["RabbitMQ:Password"]!
            };

            await using var connection =
                await factory.CreateConnectionAsync();

            await using var channel =
                await connection.CreateChannelAsync();

            // 1. Exchange
            await channel.ExchangeDeclareAsync(
                exchange: "roomly.requests",
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false);

            // 2. Queue
            await channel.QueueDeclareAsync(
                queue: "reporting-service",
                durable: true,
                exclusive: false,
                autoDelete: false);

            // 3. Binding
            await channel.QueueBindAsync(
                queue: "reporting-service",
                exchange: "roomly.requests",
                routingKey: "BookingCreatedEvent");

            await channel.QueueBindAsync(
                queue: "reporting-service",
                exchange: "roomly.requests",
                routingKey: "PaymentProcessedEvent");

            // 4. Consumer
            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(
                        args.Body.ToArray());

                    using var scope = _scopeFactory.CreateScope();

                    switch (args.RoutingKey)
                    {
                        case "BookingCreatedEvent":

                            var bookingEvent =
                                JsonSerializer.Deserialize<BookingCreatedEvent>(json);

                            if (bookingEvent is null)
                                throw new Exception("Evento de reserva vacío.");

                            var bookingConsumer = scope.ServiceProvider
                                .GetRequiredService<BookingCreatedConsumer>();

                            await bookingConsumer.Consume(bookingEvent);

                            break;

                        case "PaymentProcessedEvent":

                            var paymentEvent =
                                JsonSerializer.Deserialize<PaymentProcessedEvent>(json);

                            if (paymentEvent is null)
                                throw new Exception("Evento de pago vacío.");

                            var paymentConsumer = scope.ServiceProvider
                                .GetRequiredService<PaymentProcessedConsumer>();

                            await paymentConsumer.Consume(paymentEvent);

                            break;

                        default:
                            throw new Exception(
                                $"Evento desconocido: {args.RoutingKey}");
                    }

                    await channel.BasicAckAsync(
                        deliveryTag: args.DeliveryTag,
                        multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Error procesando mensaje: {ex.Message}");

                    await channel.BasicNackAsync(
                        deliveryTag: args.DeliveryTag,
                        multiple: false,
                        requeue: false);
                }
            };

            // 5. Empezar a escuchar
            await channel.BasicConsumeAsync(
                queue: "reporting-service",
                autoAck: false,
                consumer: consumer);

            Console.WriteLine("ReportingService escuchando RabbitMQ...");
            Console.WriteLine("Queue: reporting-service");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
    }
}
