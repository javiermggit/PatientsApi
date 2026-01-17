using PatientsApi.DTOs;

namespace PatientsApi.Services;

public interface IPatientService
{
    Task<int> CreateAsync(PatientCreateDto dto);
}
