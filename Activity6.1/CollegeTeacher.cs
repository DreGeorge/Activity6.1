using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity6._1
{
    internal class CollegeTeacher : Teacher
    {
        public string UniversityName { get; set; }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"University Name: {UniversityName}");
        }
    }
}