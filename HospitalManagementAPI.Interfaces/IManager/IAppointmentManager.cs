
using HospitalManagementAPI.Models.DTOs;
using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Interfaces.IManager
{
    public interface IAppointmentManager
    {
        Task<Result<AppointmentDto>> BookAppointmentAsync(AppointmentDto appointmentDto);
        Task<Result<IEnumerable<AppointmentDto>>> GetAllAppointmentsAsync();
        Task<Result<AppointmentDto>> GetAppointmentByIdAsync(int id);
        Task<Result> UpdateAppointmentAsync(int id, AppointmentDto appointmentDto);
        Task<Result> CancelAppointmentAsync(int id);
    }
}
