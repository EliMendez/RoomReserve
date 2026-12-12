using BookingService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Interfaces.Repository
{
    public interface IBookingCommandRepository
    {
        Task<Booking?> GetByIdAsync(int bookingId);
        Task AddAsync(Booking booking);
        void Update(Booking booking);
        Task<bool> HasOverlapAsync(int roomId, DateOnly bookingDate, TimeOnly startTime, TimeOnly endTime, int? excludeBookingId = null);
    }
}
