using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;
using RentCar.Core.DTOs;

namespace RentCar.Api.Controllers
{
    public class UsersController : CustomBaseController<User>
    {
        private readonly IService<User> _userService;

        public UsersController(IService<User> service) : base(service)
        {
            _userService = service;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Add(User entity) => BadRequest();

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Update(User entity) => BadRequest();

        [HttpPost]
        public async Task<IActionResult> Add(CreateUserDto dto)
        {
            var newUser = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = dto.PasswordHash,
                RoleId = dto.RoleId
            };

            await _userService.AddAsync(newUser);
            return StatusCode(201, newUser);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserDto dto)
        {
            var updateUser = new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = dto.PasswordHash,
                RoleId = dto.RoleId
            };

            await _userService.UpdateAsync(updateUser);
            return NoContent();
        }
    }
}