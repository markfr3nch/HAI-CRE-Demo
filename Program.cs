using System;
using System.Data.SqlClient;

namespace LegacyDotNetConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Legacy .NET Console App - SQL Server Interaction");

            string connectionString = "Server=localhost;Database=LegacyDB;User Id=sa;Password=your_password;";
            string query = "SELECT TOP 5 Name FROM Customers";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    Console.WriteLine("Customer Names:");
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["Name"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
