using ClinicManagement.Entities;
using System.Linq.Expressions;
using System.Numerics;

namespace ClinicManagement.Repository.Interface
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsWithClinicsAsync(Expression<Func<Doctor, bool>>? predicate = null, CancellationToken ct = default);
        Task<Doctor?> GetDoctorByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
