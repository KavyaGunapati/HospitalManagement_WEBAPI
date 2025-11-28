
using AutoMapper;
using HospitalManagementAPI.DataAccess.Entities;
using HospitalManagementAPI.Models.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HospitalManagementAPI.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Doctor → DoctorDto
            CreateMap<Doctor, DoctorDto>().ReverseMap();

            // Appointment → AppointmentDto
            CreateMap<Appointment, AppointmentDto>().ReverseMap();
        }
    }
}
