using ReportingService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Interfaces.Repository
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);


        Task<Booking?> GetByIdAsync(int bookingId);
        Task<IEnumerable<Booking>> GetAllAsync(DateOnly StartDate, DateOnly EndDate);
    }
}
