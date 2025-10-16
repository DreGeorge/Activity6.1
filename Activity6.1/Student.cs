using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity6._1
{

    internal class Student : Person
    {
        public string StudentID { get; set; }
        public string GradeLevel { get; set; }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Student ID: {StudentID}");
            Console.WriteLine($"Grade Level: {GradeLevel}");
        }
    }
}