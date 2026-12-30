using AutoMapper;
using revesionAPI.DTOs.DepartementDTO;
using revesionAPI.DTOs.GuestDTO;
using revesionAPI.DTOs.RoomDTO;
using revesionAPI.DTOs.StaffDTO;
using revesionAPI.Models;

namespace revesionAPI.Mapping
{
    public class AllProfiles : Profile
    {
        public AllProfiles() 
        { 
            CreateMap<CreateDepartementDto, Department>().ReverseMap();
            CreateMap<CreateGuestDto,Guest>().ReverseMap();
            CreateMap<GetGuestDto, Guest>().ReverseMap();
            CreateMap<CreateStaffDto, Staff>().ReverseMap();
            CreateMap< Staff, GetStaffDto>().ReverseMap();
            CreateMap<Room, GetRoomDto>().ReverseMap();
            
        }
    }
}
