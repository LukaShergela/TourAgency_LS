namespace TourAgency.Entities;

public class Hotels
{
    public int HotelId { get; set; }
    public string HotelName { get; set; } = null!;
    public byte Stars { get; set; }
    public decimal PricePerNight { get; set; }
    public bool IncludesBreakfast { get; set; }
    public int CityId { get; set; } 
    public City City { get; set; } = null!;
    public ICollection<TourCities> TourCities { get; set; } = null!;
    public ICollection<HotelServices> HotelServices { get; set; } = null!;
}