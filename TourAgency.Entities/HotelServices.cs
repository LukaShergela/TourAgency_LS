namespace TourAgency.Entities;

public class HotelServices
{
    public int HotelServiceId { get; set; }
    public string ServiceName { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public ICollection<Hotels> Hotels { get; set; } = null!;
}
