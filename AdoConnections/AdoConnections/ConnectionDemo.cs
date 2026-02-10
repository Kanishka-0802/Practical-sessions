using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdoConnections
{
    internal class ConnectionDemo
    {
        public void ShowEmployee()
        {

            SqlConnection con = new SqlConnection("Integrated Security = true; Database = master; Server = (localdb)\\MSSQLLocalDB");


            con.Open();
            string query = @"select e.EmpID, e.EmpName, e.Salary, e.DateOfJoin, d.DeptName
                         from Employee e
                         inner join Department_01 d ON e.DeptID = d.DeptID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Console.WriteLine($"{dr["EmpID"]}   {dr["EmpName"]}   {dr["Salary"]}   {dr["DateOfJoin"]}   {dr["DeptName"]}");
                }
            }
        }


        public void AddEmployee()
        {
            Console.Write("Enter EmployeeName: ");
            string empname = Console.ReadLine();
            Console.Write("Enter EmployeeSalary: ");
            decimal sal = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Enter Employee Date of Join : ");
            DateTime doj = Convert.ToDateTime(Console.ReadLine());
            Console.Write("Enter Department ID: ");
            int deptId = Convert.ToInt32(Console.ReadLine());

            SqlConnection con = new SqlConnection("Integrated security=true;database=master;server=(localdb)\\MSSQLLocalDB");
            con.Open();



            SqlCommand cmd = new SqlCommand(
        $"insert into Employee values ('{empname}', {sal}, '{doj:yyyy-MM-dd}', {deptId})", con);

            int rowaffected = cmd.ExecuteNonQuery();

            Console.WriteLine("Total Records Inserted is " + rowaffected);


            con.Close();
        }
        public void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            int empId = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection("Integrated security=true;database=master;server=(localdb)\\MSSQLLocalDB"))
            {
                con.Open();


                SqlCommand cmdEmp = new SqlCommand("delete from Employee WHERE EmpId=@EmpId", con);
                cmdEmp.Parameters.AddWithValue("@EmpId", empId);
                int empRows = cmdEmp.ExecuteNonQuery();


                SqlCommand cmdDept = new SqlCommand("delete from Department_01 where DeptID not in (select  DeptID from Employee)", con);
                int deptRows = cmdDept.ExecuteNonQuery();

                Console.WriteLine($"Employee rows deleted: {empRows}, Department rows deleted: {deptRows}");
            }
        }

        public void UpdateEmployee()
        {
            Console.Write("Enter Employee ID to update: ");
            int empId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter new Salary: ");
            decimal newSalary = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter new Department Name: ");
            string newDeptName = Console.ReadLine();

            using (SqlConnection con = new SqlConnection("Integrated security=true;database=master;server=(localdb)\\MSSQLLocalDB"))
            {
                con.Open();


                SqlCommand cmdEmp = new SqlCommand(
                    $"update  Employee set Salary = {newSalary} where EmpId = {empId}", con);

                int empRows = cmdEmp.ExecuteNonQuery();

                SqlCommand cmdDept = new SqlCommand(
                    $"update Department_01 set DeptName = '{newDeptName}' " +
                    $"where DeptID = (select DeptID from Employee where EmpId = {empId})", con);

                int deptRows = cmdDept.ExecuteNonQuery();

                Console.WriteLine($"Employee rows updated: {empRows}, Department rows updated: {deptRows}");
            }
        }


        public void Showprocedure()
        {
            // display all records from employee table

            SqlConnection con = new SqlConnection("Integrated security=true;database=master;server=(localdb)\\MSSQLLocalDB");
            con.Open(); // creates a new connection

            // writes a command

            SqlCommand cmd = new SqlCommand("sp_getemp", con);

            SqlParameter p1 = new SqlParameter("@d", 40); // create a parameter
            SqlParameter p2 = new SqlParameter("@sal", 40000);
            cmd.Parameters.Add(p1);// attaching paramater to procedure
            cmd.Parameters.Add(p2);


            cmd.CommandType = CommandType.StoredProcedure;// represents type of command u are trying to execute
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read()) // run the loop only if record is found 
            {
                // it reads row by row

                Console.WriteLine($"{dr[0]}   {dr[1]}   {dr[2]}    {dr[3]}    {dr[4]}");

            }



            con.Close();

        }
        public void EmpTransaction()
        {

            SqlTransaction tr = null;

            try
            {
                // Add records to employee table
                SqlConnection con = new SqlConnection("Integrated security=true;database=master;server=(localdb)\\MSSQLLocalDB");
                con.Open(); // creates a new connection

                tr = con.BeginTransaction();// starts the transaction
                                            // writes a command

                SqlCommand cmd1 = new SqlCommand("insert into one values(2,'vijay')", con);
                SqlCommand cmd2 = new SqlCommand("insert into two values(1,'vijay')", con);

                cmd1.Transaction = tr;// now cmd1 will be part of transaction
                cmd2.Transaction = tr;// now cmd2 will be part of transaction
                int rowaffected1 = cmd1.ExecuteNonQuery();
                int rowaffected2 = cmd2.ExecuteNonQuery();
                Console.WriteLine("Total Records Inserted is " + rowaffected1);
                Console.WriteLine("Total Records Inserted is " + rowaffected2);
                tr.Commit();
                con.Close();

            }
            catch (Exception ex)
            {
                tr.Rollback();
                Console.WriteLine("Could not complete.. try again...");
            }




        }
    }
    }
