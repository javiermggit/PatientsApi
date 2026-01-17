using PatientsApi.DTOs;
using PatientsApi.Models;
using PatientsApi.Repositories;

namespace PatientsApi.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _repo;

    public PatientService(IPatientRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> CreateAsync(PatientCreateDto dto)
    {
        if (await _repo.ExistsAsync(dto.DocumentType, dto.DocumentNumber))
            throw new Exception("Paciente duplicado");

        var patient = new Patient
        {
            DocumentType = dto.DocumentType,
            DocumentNumber = dto.DocumentNumber,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            BirthDate = dto.BirthDate,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(patient);
        await _repo.SaveAsync();

        return patient.PatientId;
    }
}
