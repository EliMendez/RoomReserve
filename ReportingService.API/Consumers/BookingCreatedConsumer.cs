using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using ReportingService.Application.Features.CreateBooking;
using ReportingService.Application.Interfaces.Repository;
using ReportingService.Domain.Entities;
using ReportingService.Domain.Enums;
using RoomReserve.Contracts.Bookings;

namespace ReportingService.API.Consumers
{
    public class BookingCreatedConsumer
    {
        private readonly IMediator _mediator;
        public BookingCreatedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(BookingCreatedEvent message)
        {
            Console.WriteLine($"Booking Status: '{message.Status}'");
            Console.WriteLine($"Payment Status: '{message.PaymentStatus}'");
            var command = new CreateBookingCommand(
                RoomId: message.RoomId,
                RoomName: message.RoomName,
                BookingDate: message.BookingDate,
                StartTime: message.StartTime,
                EndTime: message.EndTime,
                NumberOfAttendees: message.NumberOfAttendees,
                Total: message.Total,
                Status: message.Status,
                PaymentStatus: message.PaymentStatus,
                CreatedAt: message.CreatedAt
            );

            await _mediator.Send(command);
        }
    }
}
