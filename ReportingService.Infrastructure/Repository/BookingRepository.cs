using Microsoft.EntityFrameworkCore;
using ReportingService.Application.Interfaces.Repository;
using ReportingService.Domain.Entities;
using ReportingService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Infrastructure.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;
        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllAsync(DateOnly StartDate, DateOnly EndDate)
        {
            return await _context.Bookings.Where(x => x.BookingDate >= StartDate && x.BookingDate <= EndDate).ToListAsync();
        }

        public Task<Booking?> GetByIdAsync(int bookingId)
        {
            return _context.Bookings.FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }


    }
}
