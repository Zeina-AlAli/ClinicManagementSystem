using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(ct);
            return Ok(doctors);

        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorService.CreateDoctorAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { Id = doctor.Id }, doctor);

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> Edit(int id, UpdateDoctorDto updatedDoctor,  CancellationToken ct = default)
        {
            var isUpdated = await _doctorService.UpdateDoctorAsync(id, updatedDoctor, ct);
            return isUpdated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var isDeleted = await _doctorService.DeleteDoctorAsync(id, ct);
            return isDeleted? NoContent() : NotFound();
        }
    }

}
