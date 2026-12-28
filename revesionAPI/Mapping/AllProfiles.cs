using AutoMapper;
using revesionAPI.DTOs.DepartementDTO;
using revesionAPI.DTOs.GuestDTO;
using revesionAPI.DTOs.StaffDTO;
using revesionAPI.Models;

namespace revesionAPI.Mapping
{
    public class AllProfiles : Profile
    {
        public AllProfiles() 
        { 
            CreateMap<CreateDepartementDto, Department>();
            CreateMap<CreateGuestDto,Guest>();
            CreateMap<GetGuestDto, Guest>();
            CreateMap<CreateStaffDto, Staff>();
            
        }
    }
}
