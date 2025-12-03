using Microsoft.EntityFrameworkCore;

namespace WebAppWithAdo.Data.Base
{
    public class BaseRepository<T> : IBase<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _table;

        public BaseRepository(DbContext context)
        {
            _context = context;
            _table = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _table.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _table.FindAsync(id);
            return entity;
        }

        public async Task<int> CreateAsync(T entity)
        {
            await _table.AddAsync(entity);
            await _context.SaveChangesAsync();

            var idProp = typeof(T).GetProperty("Id");
            return (int)idProp.GetValue(entity);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            _table.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _table.FindAsync(id);
            if (entity == null)
                return false;

            _table.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
