namespace revesionAPI.Repo.@interface
{
    public interface IGeneric<T> where T : class 
    {
        Task<ICollection<T>> GetAll();
        Task<T> GetById(int id);
        Task Add(T entity);
        Task Delete(T entity);
        void Update(T entity);
        Task Save();
    }
}
