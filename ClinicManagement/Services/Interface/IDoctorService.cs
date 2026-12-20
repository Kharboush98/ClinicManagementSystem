using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;

namespace ClinicManagement.Services.Interface
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
