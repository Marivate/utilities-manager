using System;
using System.Collections.Generic;

public class UtilitiesManager
{
    public List<ServiceRequest> Requests = new List<ServiceRequest>();

    public void AddRequest(ServiceRequest request)
    {
        Requests.Add(request);
    }

    public void DisplayQueue()
    {
        Console.WriteLine("\n=== Service Request Queue ===");
        foreach (var req in Requests)
        {
            Console.WriteLine($"{req.RequestType} | Urgency: {req.CalculateUrgency()}");
        }
    }

    public void ProcessRequests()
    {
        Console.WriteLine("\nProcessing Requests...\n");

        double highest = 0;
        ServiceRequest highestReq = null;

        foreach (var req in Requests)
        {
            double urgency = req.CalculateUrgency();

            Console.WriteLine($"--- Processing {req.RequestType} ---");
            Console.WriteLine($"Resident: {req.Resident.Name}");
            Console.WriteLine($"Urgency Score: {urgency}");

            if (urgency > highest)
            {
                highest = urgency;
                highestReq = req;
            }
        }

        Console.WriteLine("\n=== Summary ===");
        if (highestReq != null)
        {
            Console.WriteLine($"Highest Urgency Request: {highestReq.RequestType} ({highest})");
        }
    }
}