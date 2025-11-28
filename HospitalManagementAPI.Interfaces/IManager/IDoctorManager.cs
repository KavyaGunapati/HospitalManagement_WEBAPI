
using HospitalManagementAPI.Models.DTOs;
using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Interfaces.IManager
{
    public interface IDoctorManager
    {
        Task<Result<DoctorDto>> AddDoctorAsync(DoctorDto doctorDto, string userId);
        Task<Result<IEnumerable<DoctorDto>>> GetAllDoctorsAsync();
        Task<Result<DoctorDto>> GetDoctorByIdAsync(int id);
        Task<Result> UpdateDoctorAsync(int id, DoctorDto doctorDto);
        Task<Result> DeleteDoctorAsync(int id);
    }
}
