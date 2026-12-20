using ClinicManagement.DTOs.Clinics;

namespace ClinicManagement.Services.Interface
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDto> CreateAsync(CreateClinicDto createClinicDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default);
    }
}
