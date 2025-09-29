using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2TestirovkaExp4
{
    public class StudentList
    {
        private List<Student> students;

        public StudentList(List<Student> students)
        {
            this.students = students;
        }

        public void RemoveStudentsWithThreeOrMoreTwos()
        {
            students = students.Where(s => s.Grades.Count(g => g == 2) < 3).ToList();
        }

        public List<Student> GetScholarshipStudents()
        {
            return students.Where(s => s.Grades.All(g => g >= 4)).ToList();
        }

        public List<Student> GetAllStudents() => students;
    }
}