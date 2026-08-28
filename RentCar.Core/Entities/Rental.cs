using System;
using System.Collections.Generic;
using System.Text;

namespace RentCar.Core.Entities
{
    public class Rental : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public int RenterId { get; set; }
        public User? Renter { get; set; }

    }
}
