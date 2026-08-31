using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;
using RentCar.Core.DTOs;

namespace RentCar.Api.Controllers
{
    public class RentalsController : CustomBaseController<Rental>
    {
        private readonly IService<Rental> _rentalService;

        public RentalsController(IService<Rental> service) : base(service)
        {
            _rentalService = service;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Add(Rental entity) => BadRequest();

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Update(Rental entity) => BadRequest();

        [HttpPost]
        public async Task<IActionResult> Add(CreateRentalDto dto)
        {
            var newRental = new Rental
            {
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TotalPrice = dto.TotalPrice,
                CarId = dto.CarId,
                RenterId = dto.RenterId
            };

            await _rentalService.AddAsync(newRental);
            return StatusCode(201, newRental);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateRentalDto dto)
        {
            var updateRental = new Rental
            {
                Id = dto.Id,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TotalPrice = dto.TotalPrice,
                CarId = dto.CarId,
                RenterId = dto.RenterId
            };

            await _rentalService.UpdateAsync(updateRental);
            return NoContent();
        }
    }
}