using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity6._1
{
    internal class Teacher : Person
    {
        public string EmployeeID { get; set; }
        public string Subject { get; set; }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Employee ID: {EmployeeID}");
            Console.WriteLine($"Subject: {Subject}");
        }
    }
}