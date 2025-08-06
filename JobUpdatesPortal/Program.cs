using JobUpdatesPortal.Models; // Change this namespace as per your scaffolded models
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using var context = new JobUpdatesContext();

        while (true)
        {
            Console.WriteLine("\n--- Job Portal ---");
            Console.WriteLine("1. Show All Jobs");
            Console.WriteLine("2. Add Job");
            Console.WriteLine("3. Update Job");
            Console.WriteLine("4. Delete Job");
            Console.WriteLine("5. Get Job by ID");
            Console.WriteLine("6. Exit");
            Console.Write("Select an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllJobs(context);
                    break;
                case "2":
                    AddJob(context);
                    break;
                case "3":
                    UpdateJob(context);
                    break;
                case "4":
                    DeleteJob(context);
                    break;
                case "5":
                    GetJobById(context);
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ShowAllJobs(JobUpdatesContext context)
    {
        var jobs = context.Jobs.ToList();
        Console.WriteLine("\n--- All Jobs ---");
        foreach (var job in jobs)
        {
            Console.WriteLine($"{job.JobId}: {job.Title} at {job.Company} in {job.Location}");
        }
    }

    static void AddJob(JobUpdatesContext context)
    {
        Console.Write("Enter Title: ");
        var title = Console.ReadLine();

        Console.Write("Enter Company: ");
        var company = Console.ReadLine();

        Console.Write("Enter Location: ");
        var location = Console.ReadLine();

        Console.Write("Enter Description: ");
        var description = Console.ReadLine();

        var job = new Job
        {
            Title = title,
            Company = company,
            Location = location,
            Description = description,
            Posteddate = DateOnly.FromDateTime(DateTime.Now)
        };

        context.Jobs.Add(job);
        context.SaveChanges();
        Console.WriteLine("Job added successfully!");
    }

    static void UpdateJob(JobUpdatesContext context)
    {
        Console.Write("Enter Job ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int jobId))
        {
            var job = context.Jobs.Find(jobId);
            if (job != null)
            {
                Console.Write("Enter New Title: ");
                job.Title = Console.ReadLine();

                Console.Write("Enter New Company: ");
                job.Company = Console.ReadLine();

                Console.Write("Enter New Location: ");
                job.Location = Console.ReadLine();

                Console.Write("Enter New Description: ");
                job.Description = Console.ReadLine();

                context.SaveChanges();
                Console.WriteLine("Job updated successfully!");
            }
            else
            {
                Console.WriteLine("Job not found.");
            }
        }
    }

    static void DeleteJob(JobUpdatesContext context)
    {
        Console.Write("Enter Job ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int jobId))
        {
            var job = context.Jobs.Find(jobId);
            if (job != null)
            {
                context.Jobs.Remove(job);
                context.SaveChanges();
                Console.WriteLine("Job deleted successfully!");
            }
            else
            {
                Console.WriteLine("Job not found.");
            }
        }
    }

    static void GetJobById(JobUpdatesContext context)
    {
        Console.Write("Enter Job ID to view: ");
        if (int.TryParse(Console.ReadLine(), out int jobId))
        {
            var job = context.Jobs.FirstOrDefault(j => j.JobId == jobId);
            if (job != null)
            {
                Console.WriteLine($"\nTitle: {job.Title}");
                Console.WriteLine($"Company: {job.Company}");
                Console.WriteLine($"Location: {job.Location}");
                Console.WriteLine($"Description: {job.Description}");
                Console.WriteLine($"Posted Date: {job.Posteddate}");
            }
            else
            {
                Console.WriteLine("Job not found.");
            }
        }
    }
}
