using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Dto.Bookings
{
    public record BookingReadDto
    (
        int BookingId,
        int RoomId,
        DateTime BookingDate,
        TimeSpan StartTime,
        TimeSpan EndTime,
        int NumberOfAttendees,
        decimal Total,
        string Status,
        string PaymentStatus
    );
}
