using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;

namespace RentCar.Api.Controllers
{
    public class CarsController : CustomBaseController<Car>
    {   
        public CarsController(IService<Car> service) : base(service)
        {
        }
    }
}