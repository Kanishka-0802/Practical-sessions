using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirstDemo
{
    internal class CRUDDEMO
    {
        Model1 dc = new Model1();
        //    public void Display()
        //    {

        //        var res = from t in dc.IPLs
        //                  select t;

        //        foreach (var item in res)
        //        {
        //            Console.WriteLine(item.TeamID + ":" + item.TeamName + ":" + item.State + ":" + item.Captain);
        //        }
        //    }


        //    public void Insert()
        //    {


        //        Ipl ob = new Ipl() { TeamID = 1, TeamName = "RCB", Captain = "Virat", State = "Karnataka" };

        //        dc.IPLs.Add(ob);
        //        int i = dc.SaveChanges();
        //        Console.WriteLine("total rows inserted is " + i);
        //    }

     

        public void insertnewstudents()
        {
            try
            {


                Student s = new Student()
                {
                    Studentid = 100,
                    Studentname = "Raj",  // invalid
                    DOB = DateTime.Now,
                    Class = 10, // invalid
                    Email = "raj@gmail.com"// invalid
                };

                dc.Students.Add(s);
                int res = dc.SaveChanges();
                Console.WriteLine("total record inserted is " + res);
            }
            catch (Exception ex)
            {

                var res = dc.GetValidationErrors();

                foreach (var item in res)
                {
                    if (item.ValidationErrors.Count > 0)
                    {
                        foreach (var err in item.ValidationErrors)
                        {
                            Console.WriteLine(err.ErrorMessage);
                        }

                    }
                }

            }
        }
    }


}
