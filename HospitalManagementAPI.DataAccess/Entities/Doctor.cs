
namespace HospitalManagementAPI.DataAccess.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }

        // Foreign Key
        public string UserId { get; set; } = string.Empty;

        // Navigation property
        public User User { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}

