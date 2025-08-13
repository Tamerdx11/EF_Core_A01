using EF_Core_A01.Data;
using EF_Core_A01.Models;
using EF_Core_A01.Repository;

namespace EF_Core_A01;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new ITIContext();

        /*
         *  I Have Used Repository Pattern in this project to implement the CRUD operations.
        */

        var students = new Repository<Student>(context);
        var instructors = new Repository<Instructor>(context);
        var courses = new Repository<Course>(context);
        // and so on for other entities...

        /* CRUD Operations => assume that the database contains data :) */
        // Example: Adding
        var newcourse = new Course()
        {
            Name = "C#",
            Description = "Programming Language",
            Duration = 120,
            Top_Id = 1
        };

        courses.Add(newcourse);

        // Example: Updating
        newcourse.Duration = 150; // Update the duration
        courses.Update(newcourse);

        // Example: Getting all courses
        var Course = courses.GetAll().First();
        Console.WriteLine($"ID: {Course.Id} : Course Name: {Course.Name}\nDuration:{Course.Duration} Hours, Description: {Course.Description} ");

        // Example: Deleting
        courses.Delete(1);



        
        Console.ReadKey();
    }
}
