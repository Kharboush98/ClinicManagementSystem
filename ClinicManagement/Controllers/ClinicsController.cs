using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            this._clinicService = clinicService;
        }

        [HttpGet] // Get BaseUrl/api/clinics
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            var clinic = await _clinicService.GetAllAsync(ct);
            return Ok(clinic);
        }

        [HttpGet("{id:int}")] // Get BaseUrl/api/clinics/1
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            if (clinic is null)
                return NotFound();

            return Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto clinicDto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(clinicDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, UpdateClinicDto clinicDto, CancellationToken ct)
        {
            var res = await _clinicService.UpdateAsync(id, clinicDto, ct);
            return res ?  NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ChangeResult(int id, UpdateClinicStatusDto clinicDto, CancellationToken ct)
        {
            var res = await _clinicService.ChangeStatusAsync(id, clinicDto, ct);
            return res ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var res = await _clinicService.DeleteAsync(id, ct);
            return res ? NoContent() : NotFound();
        }
    }
}
