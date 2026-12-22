using ClinicManagement.DTOs.Patients;

namespace ClinicManagement.Services.Interface
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PatientDto> CreateAsync(CreatePatientDto patientDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePatientDto patientDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
