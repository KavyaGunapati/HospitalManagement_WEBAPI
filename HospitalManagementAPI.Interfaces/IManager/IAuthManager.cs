
using HospitalManagementAPI.Models.DTOs;
using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Interfaces.IManager
{
    public interface IAuthManager
    {
        Task<Result<string>> RegisterAsync(Register registerDto);
        Task<Result<string>> LoginAsync(Login loginDto);
        Task<Result> SignOut(string userId);
    }
}
