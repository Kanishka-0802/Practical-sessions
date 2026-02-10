namespace Core_DI_Prj.Models
{
    public class StudentRepository : IStudentRepository
    {
        public List<Student> StudentData()
        {
            return new List<Student>() {
                new Student{StudentId=1, Name="pravin", Branch="CSE",Gender="Male"},
                 new Student{StudentId=2, Name="kanishka", Branch="EEE",Gender="Female"},
                  new Student{StudentId=3, Name="hemanth", Branch="IT",Gender="Male"},
                  new Student{StudentId=4, Name="mounesh", Branch="ETC",Gender="Male"},
            };
        }

        public Student Get(int id)
        {
            return StudentData().FirstOrDefault(s => s.StudentId == id) ?? new Student();
        }

        public List<Student> GetAll()
        {
            return StudentData();
        }
    }
}