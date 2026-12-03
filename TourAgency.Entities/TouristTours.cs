namespace TourAgency.Entities;

public class TouristTours
{
    public int TouristTourId { get; set; }
    public int TouristId { get; set; }
    public Tourists Tourist { get; set; } = null!;
    public int TourId { get; set; }
    public Tours Tour { get; set; } = null!;
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
}
