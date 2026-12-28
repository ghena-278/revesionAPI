using Microsoft.EntityFrameworkCore;
using revesionAPI.Context;
using revesionAPI.Models;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Repo.implementation
{
    public class StaffRepo:Genericrepo<Staff>,IStaff
    {
        private readonly AppDbContext _context;
        public StaffRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Staff>> GetStaffByIds(ICollection<int> ids)
        {
            return await _context.staffs.Where(p=>ids.Contains(p.Id)).ToListAsync();
        }
        public async Task<Staff> GetStaffByIdWithDepartement(int id)
        {
            return await _context.staffs
                .Include(s=>s.Department)
                .FirstOrDefaultAsync(o=>o.Id==id);
        }
    }
}
