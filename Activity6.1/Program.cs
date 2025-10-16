using Activity6._1;
using System;

public class Program
{
    public static void Main(string[] args)
    {
       
        Person person = new Person
        {
            FirstName = "John",
            MiddleName = "David",
            LastName = "Smith",
            Address = "123 Main St",
            Birthday = new DateTimeOffset(2005, 5, 20, 0, 0, 0, TimeSpan.Zero)
        };

        HighSchoolStudent hsStudent = new HighSchoolStudent
        {
            FirstName = "Lucy",
            MiddleName = "Anne",
            LastName = "White",
            Address = "321 Oak St",
            Birthday = new DateTimeOffset(2006, 9, 5, 0, 0, 0, TimeSpan.Zero),
            StudentID = "HS456",
            GradeLevel = "11",
            SchoolName = "Lincoln High School"
        };

       
        CollegeTeacher collegeTeacher = new CollegeTeacher
        {
            FirstName = "Sarah",
            MiddleName = "Jane",
            LastName = "Kaye",
            Address = "10 Downing St",
            Birthday = new DateTimeOffset(1985, 1, 25, 0, 0, 0, TimeSpan.Zero),
            EmployeeID = "CT900",
            Subject = "Computer Science",
            UniversityName = "Metro University"
        };

      
        Teacher teacher = new Teacher
        {
            FirstName = "Mark",
            MiddleName = "John",
            LastName = "Brown",
            Address = "789 Maple Rd",
            Birthday = new DateTimeOffset(1980, 2, 10, 0, 0, 0, TimeSpan.Zero),
            EmployeeID = "T001",
            Subject = "Mathematics"
        };

       
        Student student = new Student
        {
            FirstName = "Alice",
            MiddleName = "Marie",
            LastName = "Reyes",
            Address = "456 Elm St",
            Birthday = new DateTimeOffset(2007, 8, 15, 0, 0, 0, TimeSpan.Zero),
            StudentID = "S123",
            GradeLevel = "10"
        };


        
        Console.WriteLine("--- Person ---");
        person.DisplayInfo();

        Console.WriteLine("\n--- Simple Student ---");
        student.DisplayInfo();

        Console.WriteLine("\n--- Simple Teacher ---");
        teacher.DisplayInfo();

        Console.WriteLine("\n--- High School Student ---");
        hsStudent.DisplayInfo();

        Console.WriteLine("\n--- College Teacher ---");
        collegeTeacher.DisplayInfo();
    }
}