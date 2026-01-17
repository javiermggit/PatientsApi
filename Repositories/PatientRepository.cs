using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PatientsApi.Data;
using PatientsApi.Models;

namespace PatientsApi.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _context;

    public PatientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Patient patient)
        => await _context.Patients.AddAsync(patient);

    public async Task<Patient?> GetByIdAsync(int id)
        => await _context.Patients.FindAsync(id);

    public async Task<bool> ExistsAsync(string docType, string docNumber)
        => await _context.Patients
            .AnyAsync(p => p.DocumentType == docType && p.DocumentNumber == docNumber);

    public IQueryable<Patient> Query()
        => _context.Patients.AsQueryable();

    public async Task SaveAsync()
        => await _context.SaveChangesAsync();

    public void Remove(Patient patient)
    {
        _context.Patients.Remove(patient);
    }

    public async Task<List<Patient>> GetPatientsAfterDateAsync(DateTime date)
    {
        return await _context.Patients
            .FromSqlRaw("EXEC GetPatientsAfterDate @Date",
                new SqlParameter("@Date", date))
            .ToListAsync();
    }
}


