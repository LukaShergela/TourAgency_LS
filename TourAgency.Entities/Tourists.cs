namespace TourAgency.Entities;
using System.ComponentModel.DataAnnotations;

public class Tourists
{
    public int TouristId { get; set; }
    [RegularExpression(@"^[a-zA-Zა-ჰ]+$")]
    public string TouristName { get; set; } = null!;
    [RegularExpression(@"^[a-zA-Zა-ჰ]+$")]
    public string TouristSurname { get; set; } = null!;
    [RegularExpression(@"^[0-9]{11}$")]
    public string TouristPersonalNumber { get; set; } = null!;
    [RegularExpression(@"^[0-9]{9}$")]
    public string PhoneNumber { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public ICollection<TouristTours> TouristTours { get; set; } = null!;
}
