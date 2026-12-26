using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Implementation
{
    public class DoctorRepository :IDoctorRepository
    {
        private readonly ClinicDbContext _context;

        public DoctorRepository(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _context.Doctors
               .Include(d => d.DoctorClinic).AsNoTracking()
               .ToListAsync();
            return doctors;
        }

        public async Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _context.Doctors
               .Include(d => d.DoctorClinic)
               .FirstOrDefaultAsync(d => d.Id == id, ct);

            return doctor;
        }
    }
}
