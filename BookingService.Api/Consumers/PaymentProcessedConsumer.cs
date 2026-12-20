using BookingService.Application.Features.Bookings.UpdatePaymentStatus;
using MediatR;
using RoomReserve.Contracts.Payments;

namespace BookingService.Api.Consumers
{
    public class PaymentProcessedConsumer
    {
        private readonly IMediator _mediator;
        public PaymentProcessedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(PaymentProcessedEvent request)
        {

            Console.WriteLine("=================================");
            Console.WriteLine("PaymentProcessed RECIBIDO");
            Console.WriteLine($"BookingId: {request.BookingId}");
            Console.WriteLine($"Status: {request.Status}");
            Console.WriteLine("=================================");

            var command = new UpdatePaymentStatusCommand(
                BookingId: request.BookingId,
                PaymentStatus: request.Status
            );

            await _mediator.Send(command);
        }
    }
}
