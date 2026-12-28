using revesionAPI.Models;

namespace revesionAPI.Repo.@interface
{
    public interface IGuest : IGeneric<Guest>
    {
        Task<ICollection<Guest>> GetGuest();
        Task<Guest> GetGuestWithStaffAndRoom(int id);

    }
}
