using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBack.Application.Entities;
using PruebaTecnicaBack.Application.Interfaces;
using PruebaTecnicaBack.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PruebaTecnicaBack.Infrastructure.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            
            return await _context.Reservations.AsNoTracking().ToListAsync();
        }

        public async Task<Reservation?> GetByIdAsync(int id)
        {
            
            return await _context.Reservations.FindAsync(id);
        }

        public async Task AddAsync(Reservation reservation)
        {
            
            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Reservation reservation)
        {
            
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }
        }
    }
}