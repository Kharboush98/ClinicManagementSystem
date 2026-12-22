using ClinicManagement.Enums;

namespace ClinicManagement.DTOs.Patients
{
    public class UpdatePatientDto
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
