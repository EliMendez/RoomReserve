using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Bookings.UpdateBooking
{
    public record UpdateBookingCommand
    (
        int BookingId,
        int RoomId,
        DateOnly BookingDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int NumberOfAttendees
    ): IRequest<bool>;
}
