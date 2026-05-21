using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CompanyCRUD.Models;

namespace CompanyCRUD.DataAccess
{
    public class EmployeeRepository
    {
        // Строка подключения - ИЗМЕНИ НА СВОЮ!
        private readonly string _connectionString =
            "Server=(localdb)\\MSSQLLocalDB.;Database=CompanyDB;Integrated Security=True;";

        // Получить всех сотрудников
        public List<Employee> GetAll()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, FullName, Position, Department, Salary FROM Employees";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Position = reader.GetString(2),
                        Department = reader.GetString(3),
                        Salary = reader.GetDecimal(4)
                    });
                }
            }
            return employees;
        }

        // Добавить сотрудника
        public void Add(Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Employees (FullName, Position, Department, Salary) 
                               VALUES (@FullName, @Position, @Department, @Salary)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FullName", employee.FullName);
                command.Parameters.AddWithValue("@Position", employee.Position);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Salary", employee.Salary);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // Обновить сотрудника
        public void Update(Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Employees 
                               SET FullName = @FullName, 
                                   Position = @Position, 
                                   Department = @Department, 
                                   Salary = @Salary 
                               WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@FullName", employee.FullName);
                command.Parameters.AddWithValue("@Position", employee.Position);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Salary", employee.Salary);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // Удалить сотрудника
        public void Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Employees WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}