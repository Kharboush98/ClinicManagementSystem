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
        private readonly IDoctorRepository _doctorRepo;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepo, IMapper mapper)
        {
            this._doctorRepo = doctorRepo;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepo.GetAllDoctorsWithClinicsAsync(ct: ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetDoctorByIdWithClinicAsync(id, ct);
            if (doctor is null)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(createDoctorDto);
            await _doctorRepo.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id, ct);
            if(doctor is null)
                return false;

            _mapper.Map(updateDoctorDto, doctor);
            var res = await _doctorRepo.UpdateAsync(doctor, ct);
            return res > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _doctorRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            var res = await _doctorRepo.DeleteAsync(clinic, ct);
            return res > 0;
        }


    }
}
