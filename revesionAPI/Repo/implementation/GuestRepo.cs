using Microsoft.EntityFrameworkCore;
using revesionAPI.Context;
using revesionAPI.Models;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Repo.implementation
{
    public class GuestRepo : Genericrepo<Guest>, IGuest
    {
        private readonly AppDbContext _context;
        public GuestRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<ICollection<Guest>> GetGuest()
        {
            return await _context.guests
                .Include(o=>o.Staffs)
                .Include(o=>o.Room)
                .ToListAsync();
        }

        public async Task<Guest> GetGuestWithStaffAndRoom(int id)
        {
            return await _context.guests.Include(o => o.Staffs).Include(o => o.Room).FirstOrDefaultAsync(h => h.Id == id);
        }
    }
}
