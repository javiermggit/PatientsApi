using System.ComponentModel.DataAnnotations;

namespace PatientsApi.DTOs;

public class PatientUpdateDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
}
