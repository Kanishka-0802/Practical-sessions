using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_framework
{

    internal class TaskDemo

    {
        masterEntities ob = new masterEntities();
        //1. display matching  records of employee  and depeatment from database

        public void MatchRecord()
        {
            var res = from e in ob.Emp_E join d in ob.Dept_E on e.DeptID equals d.DeptID
                       select new
                       {
                           id = d.DeptID,
                           Dept = d.DeptName,
                           Name = e.EmpName
                       };
            foreach (var item in res)
            {
                Console.WriteLine($" ID : {item.id}   Employee: {item.Name}, Department: {item.Dept}");
            }


        }
    }
}
