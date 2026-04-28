public class ServiceRequest
{
    public string RequestType { get; set; }
    public int Priority { get; set; } // 1–5
    public int Severity { get; set; } // 1–10
    public int EstimatedHours { get; set; }
    public Resident Resident { get; set; }

    public ServiceRequest(string type, int priority, int severity, int hours, Resident resident)
    {
        RequestType = type;
        Priority = priority;
        Severity = severity;
        EstimatedHours = hours;
        Resident = resident;
    }

    public double CalculateUrgency()
    {
        return Priority * 2 + Severity * 3 + (10 - EstimatedHours);
    }
}