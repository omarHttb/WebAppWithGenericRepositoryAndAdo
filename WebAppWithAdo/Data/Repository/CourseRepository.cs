using Microsoft.Data.SqlClient;
using WebAppWithAdo.Data.Base;
using WebAppWithAdo.Data.Interface;
using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Repository
{
    public class CourseRepository : BaseRepository<Course>, ICourse
    { 
        public CourseRepository(AppDbContext context) : base(context)
        {
        }
    }
}
