using ClinicManagementSystem.DTOs.DoctorDTOs;
using System.Runtime.CompilerServices;

namespace ClinicManagementSystem.Services.Contract
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetDoctorByIdAsync(int DoctorId, CancellationToken ct = default);
        Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto, CancellationToken ct = default);
        Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
        Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default);
    }
}
