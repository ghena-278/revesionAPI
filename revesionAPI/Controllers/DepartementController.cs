using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using revesionAPI.DTOs.DepartementDTO;
using revesionAPI.DTOs.GuestDTO;
using revesionAPI.Models;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartementController : ControllerBase
    {
        private readonly IGeneric<Department>_dept;
        private readonly IMapper mapper;

        public DepartementController(IGeneric<Department> dept, IMapper mapper)
        {
            _dept = dept;
            this.mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> AddDepartement(CreateDepartementDto department)
        {
            if (department == null)
                return BadRequest("No Data");
            var dept = mapper.Map<Department>(department);
            await _dept.Add(dept);
            await _dept.Save();
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> getdepart()
        {
            var guests = await _dept.GetAll();

            return Ok(guests);
        }
    }
}
