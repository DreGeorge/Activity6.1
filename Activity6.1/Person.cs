using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity6._1
{
    internal class Person
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTimeOffset Birthday { get; set; }

        public void DisplayInfo()
        {
            int age = DateTimeOffset.Now.Year - Birthday.Year;
            if (DateTimeOffset.Now < Birthday.AddYears(age))
            {
                age--;
            }

            Console.WriteLine($"Name: {FirstName} {MiddleName} {LastName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Birthday: {Birthday.ToString("yyyy-MM-dd")} (Age: {age})");
        }
    }
}