using BookingService.Application.Dto.Bookings;
using BookingService.Application.Interfaces.Repository;
using BookingService.Application.Interfaces.ServiceClient;
using BookingService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Bookings.GetByIdBooking
{
    public class GetByIdBookingHandle : IRequestHandler<GetByIdBookingQuery, BookingDto?>
    {
        private readonly IBookingQueryRepository _bookingQuery;
        private readonly IRoomServiceClient _roomService;

        public GetByIdBookingHandle(IBookingQueryRepository bookingQuery, IRoomServiceClient roomService)
        {
            _bookingQuery = bookingQuery;
            _roomService = roomService;
        }

        public async Task<BookingDto?> Handle(GetByIdBookingQuery request, CancellationToken cancellationToken)
        {
            var booking = await _bookingQuery.GetByIdAsync(request.BookingId);
            if (booking == null)
                throw new KeyNotFoundException("La reservación no existe.");

            var room = await _roomService.GetRoomByIdAsync(booking.RoomId);
            if(room == null)
                throw new KeyNotFoundException("La sala no existe.");

            var bookingDto = new BookingDto(
                BookingId: booking.BookingId,
                RoomId: booking.RoomId,
                RoomName: room.Name,
                BookingDate: DateOnly.FromDateTime(booking.BookingDate),
                StartTime: TimeOnly.FromTimeSpan(booking.StartTime),
                EndTime: TimeOnly.FromTimeSpan(booking.EndTime),
                NumberOfAttendees: booking.NumberOfAttendees,
                Total: booking.Total,
                Status: booking.Status,
                PaymentStatus: booking.PaymentStatus
            );

            return bookingDto;
        }
    }
}
