using BookingService.Application.Dto.Bookings;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Bookings.GetByIdBooking
{
    public record GetByIdBookingQuery(int BookingId): IRequest<BookingDto?>;
}
