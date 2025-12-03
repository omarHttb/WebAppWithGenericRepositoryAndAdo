using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Interface
{
    public interface ITeacher
    {
        Task<IEnumerable<Teacher>> GetAllAsync();
        Task<Teacher> GetByIdAsync(int id);
        Task<int> CreateAsync(Teacher teacher);
        Task<bool> UpdateAsync(Teacher teacher);
        Task<bool> DeleteAsync(int id);
    }
}
