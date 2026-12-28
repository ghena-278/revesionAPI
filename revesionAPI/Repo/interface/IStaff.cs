using revesionAPI.Models;

namespace revesionAPI.Repo.@interface
{
    public interface IStaff:IGeneric<Staff>
    {
        Task<Staff> GetStaffByIdWithDepartement(int id);
        Task<ICollection<Staff>> GetStaffByIds(ICollection<int> ids); 
    }
}
