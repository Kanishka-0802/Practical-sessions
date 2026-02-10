using System;
using System.Data;
using System.IO;
using System.Data.SqlClient;
using static System.Console;

namespace Employeedetails_Api.Data
{
    public class EmployeeRepository
    {
        private static string connectionDB = "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDB;Trusted_Connection=True;";

        public static void AddEmployee(int empId, string empName, int towerId, int gradeId, DateTime doj)
        {
            SqlConnection con = new SqlConnection(connectionDB);
            SqlCommand cmd = new SqlCommand("sp_InsertEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@emp_id", empId));
            cmd.Parameters.Add(new SqlParameter("@emp_name", empName));
            cmd.Parameters.Add(new SqlParameter("@tid", towerId));
            cmd.Parameters.Add(new SqlParameter("@gid", gradeId));
            cmd.Parameters.Add(new SqlParameter("@doj", doj));
            cmd.Parameters.Add(new SqlParameter("@active", 1));
            con.Open();
            cmd.ExecuteNonQuery();
            WriteLine("Data inserted successfully");
            con.Close();


        }
        public static void UpdateEmployee(int empId, int towerId, int gradeId)
        {
            SqlConnection con = new SqlConnection(connectionDB);
            SqlCommand cmd = new SqlCommand("sp_UpdateEmployeeDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@emp_id", empId));
            cmd.Parameters.Add(new SqlParameter("@tid", towerId));
            cmd.Parameters.Add(new SqlParameter("@gid", gradeId));
            con.Open();
            cmd.ExecuteNonQuery();
            WriteLine("Data updated successfully");
            con.Close();


        }
        public static void GetEmployee()
        {
            SqlConnection con = new SqlConnection(connectionDB);
            SqlCommand cmd = new SqlCommand("sp_GetEmployeeDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            WriteLine("\nEmployeeName | Tower | Grade  | TotalSalary");

            while (reader.Read())
            {
                WriteLine($"{reader["EmployeeName"]} | {reader["TowerName"]} | {reader["GradeName"]} |{reader["TotalSalary"]}");
            }
        }

        public static void DeactivateEmployee(int empId)
        {
            SqlConnection con = new SqlConnection(connectionDB);
            SqlCommand cmd = new SqlCommand("sp_DeactivateEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@emp_Id", empId));
            con.Open();

            cmd.ExecuteNonQuery();
            WriteLine("Deactivated successfully");



        }

        public static void ExporttoCsv()
        {
            SqlConnection con = new SqlConnection(connectionDB);
            SqlCommand cmd = new SqlCommand("sp_GetEmployeeDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            string folder = @"C:\Users\kanishkac\Desktop\Training_HMSA";
            string fileName = "employee_report.csv";
            string fullPath = Path.Combine(folder, fileName);
            Directory.CreateDirectory(folder);
            StreamWriter writer = new StreamWriter(fullPath);
            writer.WriteLine("----------Employee Report :--------- ");
            writer.WriteLine(" EmployeeName   |  TowerName  |  GradeName  |  TotalSalary ");
            while (reader.Read())
            {
                writer.WriteLine($" {reader["EmployeeName"]}  |  {reader["TowerName"]}  |  {reader["GradeName"]}  |  {reader["TotalSalary"]} ");
            }
            writer.Close();
            con.Close();
            WriteLine("Report exported successfully.");

        }


    }

}
