using Microsoft.Data.SqlClient;
using WebAppWithAdo.Data.Interface;
using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Repository
{
    public class EnrollmentRepository : IEnrollment
    {
        private readonly string _connectionString;

        public EnrollmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        }
        public async Task<int> CreateAsync(Enrollment enrollment)
        {
            var result = new Object();

            var connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO [Enrollment] (StudentId , TeacherId , CourseId)
                            VALUES (@StudentId, @TeacherId, @CourseId); SELECT SCOPE_IDENTITY();";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
            command.Parameters.AddWithValue("@TeacherId", enrollment.TeacherId);
            command.Parameters.AddWithValue("@CourseId", enrollment.CourseId);
            try
            {
                await connection.OpenAsync();

                result = await command.ExecuteScalarAsync();
                if (result == null)
                {
                    result = -1;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error", ex);
            }
            finally
            {
                connection.Close();
            }

            return Convert.ToInt32(result);
        }

        public async Task<IEnumerable<Enrollment>> GetAllAsync()
        {
            var enrollments = new List<Enrollment>();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("SELECT * FROM Enrollment", connection);


            try
            {
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();
                while (await reader.ReadAsync())
                {
                    enrollments.Add(new Enrollment
                    {
                        Id = reader.GetInt32(0),
                        StudentId = reader.GetInt32(1),
                        TeacherId = reader.GetInt32(2),
                        CourseId = reader.GetInt32(3)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error ", ex);

            }
            finally
            {
                connection.Close();
            }
            return enrollments;
        }

        public async Task<Enrollment> GetByIdAsync(int id)
        {
            var enrollment = new Enrollment();
            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "SELECT * FROM Enrollment WHERE EnrollmentId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);

            try
            {
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();

                if (await reader.ReadAsync())
                {
                    enrollment = new Enrollment
                    {
                        Id = reader.GetInt32(0),
                        StudentId = reader.GetInt32(1),
                        TeacherId = reader.GetInt32(2),
                        CourseId = reader.GetInt32(3)
                    };
                }
            }
            catch (System.Exception ex)
            {
                throw new Exception("error", ex);
            }
            finally
            {
                connection.Close();
            }

            return enrollment;
        }

        public async Task<bool> UpdateAsync(Enrollment enrollment)
        {
            var AffectedRows = new Object();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "UPDATE Enrollment SET StudentId = @StudentId, TeacherId = @TeacherId, CourseId = @CourseId WHERE EnrollmentId = @Id", connection);

            command.Parameters.AddWithValue("@Id", enrollment.Id);
            command.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
            command.Parameters.AddWithValue("@TeacherId", enrollment.TeacherId);
            command.Parameters.AddWithValue("@CourseId", enrollment.CourseId);


            try
            {
                await connection.OpenAsync();
                AffectedRows = await command.ExecuteNonQueryAsync();

            }
            catch (System.Exception ex)
            {
                throw new Exception("error", ex);
            }
            finally
            {
                connection.Close();
            }

            return (AffectedRows != null);
        }
    }
}
