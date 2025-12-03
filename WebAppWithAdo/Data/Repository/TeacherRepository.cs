using Microsoft.Data.SqlClient;
using WebAppWithAdo.Data.Interface;
using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Repository
{
    public class TeacherRepository : ITeacher
    {
        private readonly string _connectionString;

        public TeacherRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        }
        public async Task<int> CreateAsync(Teacher teacher)
        {
            var connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Teacher (TeacherName, TeachingSubject)
                            VALUES (@Name, @TeachingSubject); SELECT SCOPE_IDENTITY();";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", teacher.TeacherName);
            command.Parameters.AddWithValue("@TeachingSubject", teacher.TeachingSubject);
            var result = new Object();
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

        public async Task<bool> DeleteAsync(int id)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("DELETE FROM Teacher WHERE TeacherId = @Id", connection);

            command.Parameters.AddWithValue("@Id", id);

            try
            {

                await connection.OpenAsync();
                rowsAffected = await command.ExecuteNonQueryAsync();

            }
            catch (SqlException ex)
            {
                throw new Exception("Error ", ex);
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public async Task<IEnumerable<Teacher>> GetAllAsync()
        {
            var teachers = new List<Teacher>();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("SELECT * FROM Teacher", connection);


            try
            {
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();
                while (await reader.ReadAsync())
                {
                    teachers.Add(new Teacher
                    {
                        Id = reader.GetInt32(0),
                        TeacherName = reader.GetString(1),
                        TeachingSubject = reader.GetString(2)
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
            return teachers;
        }

        public async Task<Teacher> GetByIdAsync(int id)
        {
            var teacher = new Teacher();
            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "SELECT * FROM Teacher WHERE TeacherId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);

            try
            {
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();

                if (await reader.ReadAsync())
                {
                    teacher = new Teacher
                    {
                        Id = reader.GetInt32(0),
                        TeacherName = reader.GetString(1),
                        TeachingSubject = reader.GetString(2)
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

            return teacher;

        }

        public async Task<bool> UpdateAsync(Teacher teacher)
        {
            var AffectedRows = new Object();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "UPDATE Teacher SET TeacherName = @Name, TeachingSubject = @TeachingSubject WHERE TeacherId = @Id", connection);

            command.Parameters.AddWithValue("@Id", teacher.Id);
            command.Parameters.AddWithValue("@Name", teacher.TeacherName);
            command.Parameters.AddWithValue("@TeachingSubject", teacher.TeachingSubject);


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
