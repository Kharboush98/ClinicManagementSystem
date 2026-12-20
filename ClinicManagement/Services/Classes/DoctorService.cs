using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Repository.Interface;
using ClinicManagement.Services.Interface;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepo;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> doctorRepo, IMapper mapper)
        {
            this._doctorRepo = doctorRepo;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(createDoctorDto);

            var res = await _doctorRepo.AddAsync(doctor, ct);
            if (res == 0)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }
    }
}
