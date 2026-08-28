using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;

namespace RentCar.Api.Controllers
{
    public class RolesController : CustomBaseController<Role>
    {
        public RolesController(IService<Role> service) : base(service)
        {
        }
    }
}