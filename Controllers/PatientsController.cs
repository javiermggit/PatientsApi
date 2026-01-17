using Microsoft.AspNetCore.Mvc;
using PatientsApi.DTOs;
using PatientsApi.Repositories;
using PatientsApi.Services;

namespace PatientsApi.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    

    private readonly IPatientService _service;
    private readonly IPatientRepository _repo;

    public PatientsController(
      IPatientService service,
      IPatientRepository repo)
    {
        _service = service;
        _repo = repo;
    }

    [HttpPost]
    public async Task<IActionResult> Create(PatientCreateDto dto)
    {
        var id = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpGet]
    public IActionResult GetAll(
    int page = 1,
    int pageSize = 10,
    string? name = null,
    string? documentNumber = null)
    {
        var query = _repo.Query();

        if (!string.IsNullOrEmpty(name))
            query = query.Where(p =>
                (p.FirstName + " " + p.LastName).Contains(name));

        if (!string.IsNullOrEmpty(documentNumber))
            query = query.Where(p => p.DocumentNumber == documentNumber);

        var totalRecords = query.Count();

        var patients = query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            page,
            pageSize,
            totalRecords,
            data = patients
        });
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var patient = await _repo.GetByIdAsync(id);

        if (patient == null)
            return NotFound();

        return Ok(patient);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PatientUpdateDto dto)
    {
        var patient = await _repo.GetByIdAsync(id);

        if (patient == null)
            return NotFound();

        if (dto.FirstName != null)
            patient.FirstName = dto.FirstName;

        if (dto.LastName != null)
            patient.LastName = dto.LastName;

        if (dto.BirthDate.HasValue)
            patient.BirthDate = dto.BirthDate.Value;

        if (dto.PhoneNumber != null)
            patient.PhoneNumber = dto.PhoneNumber;

        if (dto.Email != null)
            patient.Email = dto.Email;

        await _repo.SaveAsync();

        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _repo.GetByIdAsync(id);

        if (patient == null)
            return NotFound();

        _repo.Remove(patient);
        await _repo.SaveAsync();

        return NoContent();
    }

    [HttpGet("created-after")]
    public async Task<IActionResult> GetCreatedAfter(DateTime date)
    {
        var result = await _repo.GetPatientsAfterDateAsync(date);
        return Ok(result);
    }


}
