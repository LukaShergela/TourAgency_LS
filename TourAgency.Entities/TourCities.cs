namespace TourAgency.Entities;

public class TourCities
{
    public int TourCityId { get; set; }
    public int TourId { get; set; } 
    public Tours Tour { get; set; } = null!;
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public int? HotelId { get; set; }
    public Hotels? Hotel { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
