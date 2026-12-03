namespace TourAgency.Entities;

public class Tours
{
    public int TourId { get; set; }
    public string TourName { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal TourPrice { get; set; }
    public int TourDuration { get; set; }
    public string TourCode { get; set; } = null!;
    public ICollection<TourCities> TourCities { get; set; } = null!;
    public ICollection<TouristTours> TouristTours { get; set; } = null!;
}
