
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models.DTOs
{
    public class AppointmentDto
    {
        [Required(ErrorMessage = "Date is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "DoctorId is required.")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "PatientId is required.")]
        public string PatientId { get; set; } = string.Empty;
    }
}
