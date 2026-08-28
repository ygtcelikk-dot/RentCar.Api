using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;

namespace RentCar.Api.Controllers
{
    public class UsersController : CustomBaseController<User>
    {
        public UsersController(IService<User> service) : base(service)
        {
        }
    }
}