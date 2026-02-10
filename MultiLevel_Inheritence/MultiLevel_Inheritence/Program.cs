
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiLevel_Inheritence
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Professor professor1 = new Professor() { Name ="Kevin",Course = "Science"};
            //professor.Name = "kanishka";
            //professor.Course = "Artificial Intelligence";
            professor1.ShowCourse();
            professor1.ShowCourse();
            professor1.ConductResearch();
            Console.ReadLine();
                

            }
        }
}
