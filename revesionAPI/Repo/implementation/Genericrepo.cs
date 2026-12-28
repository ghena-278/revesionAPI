using Microsoft.EntityFrameworkCore;
using revesionAPI.Context;
using revesionAPI.Repo.@interface;

namespace revesionAPI.Repo.implementation
{
    public class Genericrepo<T> : IGeneric<T> where T : class
    {
        private readonly AppDbContext _context;
        private DbSet<T> _dbSet;

        public Genericrepo(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task Add(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task Delete(T entity)
        {
            _context.Remove(entity);
        }

        public async Task<ICollection<T>> GetAll()
        {
           return await _dbSet.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task Save()
        {
           await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
             _dbSet.Update(entity);
        }
    }
}
