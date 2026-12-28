using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using revesionAPI.DTOs.GuestDTO;
using revesionAPI.DTOs.StaffDTO;
using revesionAPI.Models;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GusetController : ControllerBase
    {
        private readonly IGuest _guest;
        private readonly IStaff _staff;
        private readonly IMapper _mapper;

        public GusetController(IGuest guest, IMapper mapper, IStaff staff)
        {
            _guest = guest;
            _mapper = mapper;
            _staff = staff;
        }
        [HttpPost]
        public async Task<IActionResult> AddGuest(CreateGuestDto guestdto)
        {
            var guest = _mapper.Map<Guest>(guestdto);
            if (guestdto.staffIds != null && guestdto.staffIds.Any())
            {
                var staffmember = await _staff.GetStaffByIds(guestdto.staffIds);
                if (staffmember.Count != guestdto.staffIds.Distinct().Count())
                {
                    return BadRequest("staff ids are invalid");
                }
                guest.Staffs=staffmember.ToList();
            }
            if (guestdto.Room != null)
            {
                guest.Room=_mapper.Map<Room>(guestdto.Room);
            }
            await _guest.Add(guest);
            await _guest.Save();
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetGuests()
        {
            var guests=await _guest.GetGuest();
            var guestdto=_mapper.Map<ICollection<GetGuestDto>>(guests);
            return Ok(guestdto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> updateguest(int id,CreateGuestDto dto)
        {
            var guests = await _guest.GetGuestWithStaffAndRoom(id);
            if (guests == null)
                return BadRequest("Guest Not Found");
            _mapper.Map(dto, guests);    
            if(dto.staffIds != null)
            {
                var staff=await _staff.GetStaffByIds(dto.staffIds);
                if (staff.Count != dto.staffIds.Distinct().Count())
                {
                    return BadRequest("staff id invalid");
                }
                guests.Staffs = staff;
            }
            if(dto.Room!=null)
            {
                if (guests.Room == null)
                {
                    guests.Room=_mapper.Map<Room>(dto.Room);
                }
                
                _mapper.Map(dto.Room,guests.Room);
            }
            _guest.Update(guests);
            await _guest.Save();
            return Ok();    
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> deletguest(int id)
        {
            var guest=await _guest.GetById(id);
            if (guest == null) return BadRequest("guest not found");
            _guest.Delete(guest);
            await _guest.Save();
            return Ok();
        }
    }
}
