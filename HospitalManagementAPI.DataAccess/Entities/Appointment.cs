
namespace HospitalManagementAPI.DataAccess.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;

        // Foreign Keys
        public int DoctorId { get; set; }
        public string PatientId { get; set; } = string.Empty;

        // Navigation properties
        public Doctor? Doctor { get; set; }
        public User? Patient { get; set; }
    }
}
