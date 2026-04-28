using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Resident> residents = new List<Resident>();
        UtilitiesManager manager = new UtilitiesManager();

        Console.Write("Enter number of residents: ");
        int rCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < rCount; i++)
        {
            Console.WriteLine($"\nResident {i + 1}");
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.Write("Account Number: ");
            string acc = Console.ReadLine();

            Console.Write("Monthly Usage: ");
            double usage = double.Parse(Console.ReadLine());

            residents.Add(new Resident(name, address, acc, usage));
        }

        Console.Write("\nEnter number of service requests: ");
        int sCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < sCount; i++)
        {
            Console.WriteLine($"\nRequest {i + 1}");

            Console.Write("Select Resident Index (0-based): ");
            int index = int.Parse(Console.ReadLine());

            Console.Write("Request Type: ");
            string type = Console.ReadLine();

            Console.Write("Priority (1–5): ");
            int priority = int.Parse(Console.ReadLine());

            Console.Write("Severity (1–10): ");
            int severity = int.Parse(Console.ReadLine());

            Console.Write("Estimated Hours: ");
            int hours = int.Parse(Console.ReadLine());

            manager.AddRequest(new ServiceRequest(type, priority, severity, hours, residents[index]));
        }

        manager.DisplayQueue();
        manager.ProcessRequests();

        Console.ReadLine();
    }
}