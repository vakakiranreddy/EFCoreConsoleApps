using HostelMngmt.Models;
using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("Hostel Management System");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    ViewStudents();
                    break;
                case "3":
                    UpdateStudent();
                    break;
                case "4":
                    DeleteStudent();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddStudent()
    {
        using var context = new StudentContext();

        var student = new Student();

        Console.Write("Enter Name: ");
        student.Name = Console.ReadLine();

        Console.Write("Enter Room Number: ");
        student.RoomNumber = int.Parse(Console.ReadLine());

        Console.Write("Enter Department: ");
        student.Department = Console.ReadLine();

        student.AdmissionDate = DateTime.Now;

        context.Students.Add(student);
        context.SaveChanges();

        Console.WriteLine("Student added successfully.");
    }

    static void ViewStudents()
    {
        using var context = new StudentContext();

        var students = context.Students.ToList();

        Console.WriteLine("\n--- Student List ---");
        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Room: {s.RoomNumber}, Dept: {s.Department}, Date: {s.AdmissionDate}");
        }
    }

    static void UpdateStudent()
    {
        using var context = new StudentContext();

        Console.Write("Enter Student ID to update: ");
        int id = int.Parse(Console.ReadLine());

        var student = context.Students.Find(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.Write("Enter New Name: ");
        student.Name = Console.ReadLine();

        Console.Write("Enter New Room Number: ");
        student.RoomNumber = int.Parse(Console.ReadLine());

        Console.Write("Enter New Department: ");
        student.Department = Console.ReadLine();

        context.SaveChanges();

        Console.WriteLine("Student updated successfully.");
    }

    static void DeleteStudent()
    {
        using var context = new StudentContext();

        Console.Write("Enter Student ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        var student = context.Students.Find(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        context.Students.Remove(student);
        context.SaveChanges();

        Console.WriteLine("Student deleted successfully.");
    }
}
