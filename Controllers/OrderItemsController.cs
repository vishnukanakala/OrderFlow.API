using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Models;
using OrderFlow.API.Repositories;

namespace OrderFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IRepository<OrderItem> _repository;

        public OrderItemsController(IRepository<OrderItem> repository)
        {
            _repository = repository;
        }

        // GET: api/orderitems
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _repository.GetAllAsync();
            return Ok(items);
        }

        // GET: api/orderitems/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null)
                return NotFound($"OrderItem with id {id} not found");

            return Ok(item);
        }

        // POST: api/orderitems
        [HttpPost]
        public async Task<IActionResult> Create(OrderItem item)
        {
            await _repository.AddAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        // PUT: api/orderitems/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrderItem item)
        {
            if (id != item.Id)
                return BadRequest("ID mismatch");

            await _repository.UpdateAsync(item);
            return NoContent();
        }

        // DELETE: api/orderitems/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
