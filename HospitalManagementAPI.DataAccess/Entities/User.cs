
using Microsoft.AspNetCore.Identity;

namespace HospitalManagementAPI.DataAccess.Entities
{
        public class User : IdentityUser
        {
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;

            // Navigation property
            public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        }
    }


