using Microsoft.AspNetCore.Mvc;
using RentCar.Core.Services;

namespace RentCar.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomBaseController<T> : ControllerBase where T : class
    {
        protected readonly IService<T> _service;

        public CustomBaseController(IService<T> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _service.GetAllAsync();
            return Ok(entities);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null)
            {
                return NotFound();
            }
            return Ok(entity);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Add(T entity)
        {
            var addedEntity = await _service.AddAsync(entity);
            return Created(string.Empty, addedEntity);
        }

        [HttpPut]
        public virtual async Task<IActionResult> Update(T entity)
        {
            await _service.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            await _service.RemoveAsync(entity);
            return NoContent();
        }
    }
}