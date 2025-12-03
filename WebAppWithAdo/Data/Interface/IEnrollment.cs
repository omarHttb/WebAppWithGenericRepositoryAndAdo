using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Interface
{
    public interface IEnrollment
    {

        Task<IEnumerable<Enrollment>> GetAllAsync();
        Task<Enrollment> GetByIdAsync(int id);
        Task<int> CreateAsync(Enrollment enrollment);
        Task<bool> UpdateAsync(Enrollment enrollment);
    }
}
