using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
        }


        private void MapClinic()
        {
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Clinic, ClinicDto>();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>().ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.DoctorClinic.Name));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();

        }


    }
}
