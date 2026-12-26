using AutoMapper;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;

namespace ClinicManagementSystem.Services.Implementation
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _genericRepsitory;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> genericRepsitory,IDoctorRepository doctorRepository,  IMapper mapper )
        {
            _genericRepsitory = genericRepsitory;
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);

            var result = _mapper.Map<IEnumerable<DoctorDto>>(doctors);

            return result;
        }
        public async Task<DoctorDto?> GetDoctorByIdAsync(int DoctorId, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(DoctorId, ct);
            if (doctor is null)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctorToCreate = _mapper.Map<Doctor>(dto);
            await _genericRepsitory.AddAsync(doctorToCreate, ct);
            return _mapper.Map<DoctorDto>(doctorToCreate);
        }
        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var DoctorToUpdate = await _genericRepsitory.GetByIdAsync(id, ct);
            if (DoctorToUpdate is null)
                return false;
            DoctorToUpdate.UpdatedAt = DateTime.Now;
            var doctor = _mapper.Map(dto, DoctorToUpdate);
            return await _genericRepsitory.UpdateAsync(ct)>0;
        }
        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
            var doctorToDelete = await _genericRepsitory.GetByIdAsync(id, ct);
            if (doctorToDelete is null)
                return false;
            return await _genericRepsitory.DeleteAsync(doctorToDelete, ct) > 0;
        }





    }
}
