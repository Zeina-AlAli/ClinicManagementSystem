using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Contract
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<Doctor>> GetAllAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default);

    }
}
