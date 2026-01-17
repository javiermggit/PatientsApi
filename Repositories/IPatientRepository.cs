using PatientsApi.Models;


namespace PatientsApi.Repositories;

public interface IPatientRepository
{


    Task<List<Patient>> GetPatientsAfterDateAsync(DateTime date);
    void Remove(Patient patient);
    Task AddAsync(Patient patient);
    Task<Patient?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(string docType, string docNumber);
    IQueryable<Patient> Query();
    Task SaveAsync();
}
