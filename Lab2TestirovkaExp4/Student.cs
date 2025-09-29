using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2TestirovkaExp4
{
    public class Student
    {
        public string LastName { get; set; }
        public int[] Grades { get; set; }

        public Student(string lastName, int[] grades)
        {
            LastName = lastName;
            Grades = grades;
        }
    }
}