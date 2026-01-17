using System.ComponentModel.DataAnnotations;

namespace PatientsApi.DTOs;

public class PatientCreateDto
{
    [Required] public string DocumentType { get; set; }
    [Required] public string DocumentNumber { get; set; }
    [Required] public string FirstName { get; set; }
    [Required] public string LastName { get; set; }
    [Required] public DateTime BirthDate { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
}
