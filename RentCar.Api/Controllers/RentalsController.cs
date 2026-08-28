using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;

namespace RentCar.Api.Controllers
{
    public class RentalsController : CustomBaseController<Rental>
    {
        public RentalsController(IService<Rental> service) : base(service)
        {
        }
    }
}