using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Entities;
using RentCar.Core.Services;
using RentCar.Core.DTOs;

namespace RentCar.Api.Controllers
{
    public class CarsController : CustomBaseController<Car>
    {
        private readonly IService<Car> _carService;

        public CarsController(IService<Car> service) : base(service)
        {
            _carService = service;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Add(Car entity) => BadRequest();

        [ApiExplorerSettings(IgnoreApi = true)]
        [NonAction]
        public override async Task<IActionResult> Update(Car entity) => BadRequest();

        [HttpPost]
        public async Task<IActionResult> Add(CreateCarDto dto)
        {
            var newCar = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                Plate = dto.Plate,
                FuelType = dto.FuelType,
                TransmissionType = dto.TransmissionType,
                DailyPrice = dto.DailyPrice,
                OwnerId = dto.OwnerId
            };

            await _carService.AddAsync(newCar);
            return StatusCode(201, newCar);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCarDto dto)
        {
            var updateCar = new Car
            {
                Id = dto.Id,
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                Plate = dto.Plate,
                FuelType = dto.FuelType,
                TransmissionType = dto.TransmissionType,
                DailyPrice = dto.DailyPrice,
                OwnerId = dto.OwnerId
            };

            await _carService.UpdateAsync(updateCar);
            return NoContent();
        }
    }
}