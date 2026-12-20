using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Repository.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ClinicDbContext _dbContext;

        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsWithClinicsAsync(Expression<Func<Doctor, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Doctor> query = _dbContext.Doctors.AsNoTracking()
                                                         .Include(D => D.Clinic);

            if(predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }

        public async Task<Doctor?> GetDoctorByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Doctors.AsNoTracking()
                                           .Include(D => D.Clinic)
                                           .FirstOrDefaultAsync(D => D.Id == id , ct);
                                           
        }
    }
}
