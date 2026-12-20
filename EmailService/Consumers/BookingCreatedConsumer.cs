using EmailService.Services;
using RoomReserve.Contracts.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailService.Consumers
{
    public class BookingCreatedConsumer
    {
        private readonly IEmailSender _emailSender;

        public BookingCreatedConsumer(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }
        
        public async Task Consume(BookingCreatedEvent request)
        {
            var subject = $"Reserva #{request.BookingId}";

            var body = $"""
                La reserva se ha realizado correctamente.

                Reserva: {request.BookingId}
                Sala: {request.RoomId}
                Fecha: {request.BookingDate}
                Horario: {request.StartTime} - {request.EndTime}
                Personas: {request.NumberOfAttendees}
                Total: ${request.Total}
                """;

            await _emailSender.SendBookingConfirmationAsync(request.Email, subject, body);
        }
    }
}
