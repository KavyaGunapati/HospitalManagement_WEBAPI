
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models.DTOs
{
    public class DoctorDto
    {
        [Required(ErrorMessage = "Specialization is required.")]
        public string Specialization { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Experience must be between 1 and 50 years.")]
        public int ExperienceYears { get; set; }
    }
}
