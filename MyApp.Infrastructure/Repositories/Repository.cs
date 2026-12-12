
using Microsoft.EntityFrameworkCore;
using MyApp.Deomain.Interfaces;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public ApplicationDbContext _context { get; }
        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
    }
}
