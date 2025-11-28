
using AutoMapper;
using HospitalManagementAPI.DataAccess.Context;
using HospitalManagementAPI.DataAccess.Entities;
using HospitalManagementAPI.Interfaces.IManager;
using HospitalManagementAPI.Interfaces.IRepository;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Managers
{
    public class DoctorManager : IDoctorManager
    {
        private readonly IGenericRepository<Doctor> _repository;
        private readonly IMapper _mapper;

        public DoctorManager(IGenericRepository<Doctor> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<Result<DoctorDto>> AddDoctorAsync(DoctorDto doctorDto, string userId)
        {
            try
            {
                var doctor = _mapper.Map<Doctor>(doctorDto);
                doctor.UserId = userId;

               await _repository.AddAsync(doctor);

                return Result<DoctorDto>.SuccessResult(_mapper.Map<DoctorDto>(doctor), "Doctor added successfully.");
            }
            catch (Exception)
            {
                return Result<DoctorDto>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result<IEnumerable<DoctorDto>>> GetAllDoctorsAsync()
        {
            try
            {
                var doctors = await _repository.GetAllAsync();
                var doctorDtos = _mapper.Map<IEnumerable<DoctorDto>>(doctors);
                return Result<IEnumerable<DoctorDto>>.SuccessResult(doctorDtos);
            }
            catch (Exception)
            {
                return Result<IEnumerable<DoctorDto>>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result<DoctorDto>> GetDoctorByIdAsync(int id)
        {
            try
            {
                var doctor = await _repository.GetByIdAsync(id);
                if (doctor == null)
                    return Result<DoctorDto>.FailureResult(ErrorConstants.DoctorNotFound);

                return Result<DoctorDto>.SuccessResult(_mapper.Map<DoctorDto>(doctor));
            }
            catch (Exception)
            {
                return Result<DoctorDto>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> UpdateDoctorAsync(int id, DoctorDto doctorDto)
        {
            try
            {
                var doctor = await _repository.GetByIdAsync(id);
                if (doctor == null)
                    return Result.FailureResult(ErrorConstants.DoctorNotFound);

                _mapper.Map(doctorDto, doctor);
                await _repository.UpdateAsync(doctor);

                return Result.SuccessResult("Doctor updated successfully.");
            }
            catch (Exception)
            {
                return Result.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> DeleteDoctorAsync(int id)
        {
            try
            {
                var doctor = await _repository.GetByIdAsync(id);
                if (doctor == null)
                    return Result.FailureResult(ErrorConstants.DoctorNotFound);

                await _repository.DeleteAsync(doctor);

                return Result.SuccessResult("Doctor deleted successfully.");
            }
            catch (Exception)
            {
                return Result.FailureResult(ErrorConstants.InternalServerError);
            }
        }
    }
}
