using Microsoft.Data.SqlClient;
using System.Data;
using WebAppWithAdo.Data.Interface;
using WebAppWithAdo.Models;

namespace WebAppWithAdo.Data.Repository
{
    public class StudentRepository : IStudent
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        }
        public async Task<int> CreateAsync(Student student)
        {
            var connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Student (StudentName, StudentAge)
                            VALUES (@Name, @Age); SELECT SCOPE_IDENTITY();";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", student.StudentName);
            command.Parameters.AddWithValue("@Age", student.StudentAge);
            var result =  new Object();
            try
            {
                await connection.OpenAsync();

                result = await command.ExecuteScalarAsync();
                if (result == null) {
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
            using SqlCommand command = new SqlCommand("DELETE FROM Student WHERE StudentId = @Id", connection);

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

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            var Students = new List<Student>();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("SELECT * FROM Student", connection);


            try
            {
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();
                while (await reader.ReadAsync()) 
                {
                    Students.Add(new Student
                    {
                        Id = reader.GetInt32(0),
                        StudentName = reader.GetString(1),
                        StudentAge = reader.GetInt32(2)
                    });
                }
            }
            catch(Exception ex) 
                {
                    throw new Exception("Error ", ex);

                }
            finally
            {
                connection.Close();
            }
            return Students;
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            var Student = new Student();
             SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "SELECT * FROM Student WHERE StudentId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);

            try
            {
                
                await connection.OpenAsync();
                using SqlDataReader reader = command.ExecuteReader();

                if (await reader.ReadAsync())
                {
                    Student = new Student
                    {
                        Id = reader.GetInt32(0),
                        StudentName = reader.GetString(1),
                        StudentAge = reader.GetInt32(2)
                    };
                }
            }
            catch (System.Exception ex) 
            {
                throw new Exception("error", ex);
            }
            finally {
                connection.Close();
            }

            return Student;


        }


        public async Task<bool> UpdateAsync(Student student)
        {
            var AffectedRows = new Object();

             SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(
                "UPDATE Student SET StudentName = @Name, StudentAge = @Age WHERE StudentId = @Id", connection);

            command.Parameters.AddWithValue("@Id", student.Id);
            command.Parameters.AddWithValue("@Name", student.StudentName);
            command.Parameters.AddWithValue("@Age", student.StudentAge);

            
            try
            {
                await connection.OpenAsync();
                AffectedRows =  await command.ExecuteNonQueryAsync();

            }
            catch (System.Exception ex) {
                throw new Exception("error", ex); 
            }
            finally { 
                connection.Close(); 
            }

            return (AffectedRows != null);

        }

        public async Task<Student> GetByIdSPAsync(int id)
        {
            Student student = new Student();

            SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("SelectStudentById", connection);

            try
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id", id);
                await connection.OpenAsync();

                using SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    student = new Student
                    {
                        Id = reader["StudentId"] != DBNull.Value ? Convert.ToInt32(reader["StudentId"]) : 0,
                        StudentName = reader["StudentName"]?.ToString() ?? "",
                        StudentAge = reader["StudentAge"] != DBNull.Value ? Convert.ToInt32(reader["StudentAge"]) : 0
                        // Add other fields...
                    };
                }

            }catch (System.Exception ex) {
                throw new Exception("error", ex); 
            }
            finally { connection.Close(); }

            if (student != null) {

                return student;
            }
            else
            {
                return new Student();
            }


        }

    }
}
