namespace LinqTask6Demo
{
    // Simple model class for a flight / tour booking
    public class TravelBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public bool IsInternational { get; set; }
    }
}
