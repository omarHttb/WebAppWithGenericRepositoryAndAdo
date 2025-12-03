using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Interface
{
    public interface IStudent
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task<int> CreateAsync(Student student);
        Task<bool> UpdateAsync(Student student);
        Task<bool> DeleteAsync(int id);

        Task<Student> GetByIdSPAsync(int id);

    }
}
