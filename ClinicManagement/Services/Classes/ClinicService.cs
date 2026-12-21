using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repository.Interface;
using ClinicManagement.Services.Interface;
using Microsoft.VisualBasic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ClinicManagement.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepo, IMapper mapper)
        {
            this._clinicRepo = clinicRepo;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return null;

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            clinic.IsActive = updateClinicStatusDto.IsActive;
            var res = await _clinicRepo.UpdateAsync(clinic, ct);
            return res > 0;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            if (await _clinicRepo.AnyAsync(C => C.Name == createClinicDto.Name, ct))
                throw new ConflictException($"Clinic with name '{createClinicDto.Name}' already exists "); 

            var clinic = _mapper.Map<Clinic>(createClinicDto);
            await _clinicRepo.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            var res = await _clinicRepo.DeleteAsync(clinic, ct);
            return res > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            if (await _clinicRepo.AnyAsync(C => C.Name == updateClinicDto.Name && C.Id != id, ct))
                throw new ConflictException($"Clinic with name '{updateClinicDto.Name}' already exists ");

            _mapper.Map(updateClinicDto, clinic);
            var res = await _clinicRepo.UpdateAsync(clinic, ct);
            return res > 0;
        }
    }
}
