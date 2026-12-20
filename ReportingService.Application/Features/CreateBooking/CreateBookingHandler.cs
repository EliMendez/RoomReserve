using MediatR;
using ReportingService.Application.Interfaces.Repository;
using ReportingService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.CreateBooking
{
    internal class CreateBookingHandler : IRequestHandler<CreateBookingCommand, int>
    {
        private readonly IBookingRepository _bookingRepository;
        public CreateBookingHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;   
        }

        public async Task<int> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            var booking = new Booking
            {
                RoomId = request.RoomId,
                RoomName = request.RoomName,
                BookingDate = request.BookingDate,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                NumberOfAttendees = request.NumberOfAttendees,
                Total = request.Total,
                Status = request.Status,
                PaymentStatus = request.PaymentStatus,
                CreatedAt = request.CreatedAt
            };

            await _bookingRepository.AddAsync(booking);

            return booking.BookingId;
        }
    }
}
