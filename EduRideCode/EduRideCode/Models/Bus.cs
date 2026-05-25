public class Bus
{
    public int BusId { get; set; }

    public string BusNumber { get; set; }

    public int Capacity { get; set; }

    public int CurrentOccupancy { get; set; }

    public string Status { get; set; }

    // REMOVE THIS LINE
    // public int DriverId { get; set; }

    // FK
    public int RouteId { get; set; }

    public int TotalRouteTime { get; set; }

    public DateTime CreatedAt { get; set; }

    // REMOVE THIS Navigation
    // public Driver Driver { get; set; }

    public Route Route { get; set; }

    public Bus()
    {
        Capacity = 65;
        CurrentOccupancy = 0;
        Status = "Active";
        CreatedAt = DateTime.Now;
        BusNumber = "";
   
    }
}