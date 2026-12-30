using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using revesionAPI.DTOs.DepartementDTO;
using revesionAPI.DTOs.StaffDTO;
using revesionAPI.Models;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaff _staff;
        private readonly IGeneric<Department> _departmentRepo;
        private readonly IMapper mapper;

        public StaffController(
            IStaff staff,
            IMapper mapper,
            IGeneric<Department> departmentRepo)
        {
            _staff = staff;
            this.mapper = mapper;
            _departmentRepo = departmentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddStaff(CreateStaffDto staff)
        {
            if (staff == null)
                return BadRequest("Staff is required");

            if (staff.DepartmentId <= 0)
                return BadRequest("Invalid Department Id");

            Department departmentExists =
                await _departmentRepo.GetById(staff.DepartmentId);

            if (departmentExists == null)
                return BadRequest("Department not found.");

            var dept = mapper.Map<Staff>(staff);

            await _staff.Add(dept);
            await _staff.Save();

            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> getstaff(int id)
        {
            var staf= await _staff.GetStaffByIdWithDepartement(id);
            if (staf == null)
                return NotFound("Staff Not Found");
            var staffff=mapper.Map<GetStaffDto>(staf);
            return Ok(staffff);
        }
    }
}
