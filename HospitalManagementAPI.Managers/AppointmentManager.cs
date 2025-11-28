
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
    public class AppointmentManager : IAppointmentManager
    {
        private readonly IGenericRepository<Appointment> _repository ;
        private readonly IMapper _mapper;

        public AppointmentManager(IGenericRepository<Appointment> repository, IMapper mapper)
        {
           _repository = repository;
            _mapper = mapper;
        }

        public async Task<Result<AppointmentDto>> BookAppointmentAsync(AppointmentDto appointmentDto)
        {
            try
            {
                var appointment = _mapper.Map<Appointment>(appointmentDto);
                await _repository.AddAsync(appointment);

                return Result<AppointmentDto>.SuccessResult(_mapper.Map<AppointmentDto>(appointment), "Appointment booked successfully.");
            }
            catch
            {
                return Result<AppointmentDto>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result<IEnumerable<AppointmentDto>>> GetAllAppointmentsAsync()
        {
            try
            {
                var appointments = await _repository.GetAllAsync();
                var appointmentDtos = _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
                return Result<IEnumerable<AppointmentDto>>.SuccessResult(appointmentDtos);
            }
            catch
            {
                return Result<IEnumerable<AppointmentDto>>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result<AppointmentDto>> GetAppointmentByIdAsync(int id)
        {
            try
            {
                var appointment = await _repository.GetByIdAsync(id);
                if (appointment == null)
                    return Result<AppointmentDto>.FailureResult(ErrorConstants.AppointmentNotFound);

                return Result<AppointmentDto>.SuccessResult(_mapper.Map<AppointmentDto>(appointment));
            }
            catch
            {
                return Result<AppointmentDto>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> UpdateAppointmentAsync(int id, AppointmentDto appointmentDto)
        {
            try
            {
                var appointment = await _repository.GetByIdAsync(id);
                if (appointment == null)
                    return Result.FailureResult(ErrorConstants.AppointmentNotFound);

                _mapper.Map(appointmentDto, appointment);
                await _repository.UpdateAsync(appointment);

                return Result.SuccessResult("Appointment updated successfully.");
            }
            catch
            {
                return Result.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> CancelAppointmentAsync(int id)
        {
            try
            {
                var appointment = await _repository.GetByIdAsync(id);
                if (appointment == null)
                    return Result.FailureResult(ErrorConstants.AppointmentNotFound);

                await _repository.DeleteAsync(appointment);

                return Result.SuccessResult("Appointment canceled successfully.");
            }
            catch
            {
                return Result.FailureResult(ErrorConstants.InternalServerError);
            }
        }
    }
}
