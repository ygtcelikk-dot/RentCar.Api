namespace RentCar.Core.DTOs
{
    public class CreateRentalDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int CarId { get; set; }
        public int RenterId { get; set; }
    }
    public class UpdateRentalDto : CreateRentalDto
    {
        public int Id { get; set; }
    }
}