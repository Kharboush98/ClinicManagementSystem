using ClinicManagement.Enums;

namespace ClinicManagement.Entities
{
    public class Patient : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender{ get; set; }
    }
}
