using MediatR;
using RoomReserve.Contracts.Payments;
using ReportingService.Application.Features.UpdatePaymentStatus;
using ReportingService.Domain.Enums;

namespace ReportingService.API.Consumers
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
            Console.WriteLine($"Payment Status recibido: '{request.Status}'");
            var command = new UpdatePaymentStatusCommand(
                BookingId: request.BookingId,
                PaymentStatus: request.Status
            );

            await _mediator.Send(command);
        }
    }
}
