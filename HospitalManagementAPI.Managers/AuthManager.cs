using AutoMapper;
using HospitalManagementAPI.DataAccess.Entities;
using HospitalManagementAPI.Interfaces.IManager;
using HospitalManagementAPI.Interfaces.IServices;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Models.DTOs;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace HospitalManagementAPI.Managers
{
    public class AuthManager : IAuthManager
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        public AuthManager(IMapper mapper, SignInManager<User> signInManager, UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ITokenService tokenService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }
        public async Task<Result<string>> LoginAsync(Login loginDto)
        {
           var userExist=await _userManager.FindByEmailAsync(loginDto.Email);
            if (userExist==null) return Result<string>.FailureResult(ErrorConstants.UserNotFound);
            var result=await _signInManager.PasswordSignInAsync(userExist, loginDto.Password,false,false);
            if (!result.Succeeded) return Result<string>.FailureResult(ErrorConstants.InvalidCredentials);
            var roles = await _userManager.GetRolesAsync(userExist);
            var role=roles.FirstOrDefault()??"User";
            var token =  _tokenService.GenerateToken(userExist.UserName, role);
            return Result<string>.SuccessResult(token);
        }

        public async Task<Result<string>> RegisterAsync(Register registerDto)
        {
            try
            {
                var userExist = await _userManager.FindByEmailAsync(registerDto.Email);
                if (userExist != null) return Result<string>.FailureResult("User Already Exist");
                var newUser = new User
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    Role = registerDto.Role,
                    UserName = registerDto.FirstName + "_" + registerDto.LastName
                };
                if (!await _roleManager.RoleExistsAsync(registerDto.Role))
                    await _roleManager.CreateAsync(new IdentityRole(registerDto.Role));
                var result = await _userManager.CreateAsync(newUser, registerDto.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return Result<string>.FailureResult($"{ErrorConstants.RegistrationFailed}:{errors}");
                }
                return Result<string>.SuccessResult("Registered successfully");
            }
            catch (Exception)
            {
                return Result<string>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> SignOut(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                await _signInManager.SignOutAsync();
                return new Result { Success = true, Message = "Signed out successfully" };
            }
            catch (Exception)
            {
                return new Result { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }
    }
}
