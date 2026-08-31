namespace RentCar.Core.DTOs
{
    public class CreateCarDto
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Plate { get; set; }
        public string FuelType { get; set; }
        public string TransmissionType { get; set; }
        public decimal DailyPrice { get; set; }
        public int OwnerId { get; set; }
    }
    public class UpdateCarDto : CreateCarDto
    {
        public int Id { get; set; }
    }
}