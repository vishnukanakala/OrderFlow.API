using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Models;
using OrderFlow.API.Repositories;

namespace OrderFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogsController : ControllerBase
    {
        private readonly IRepository<Catalog> _repository;

        public CatalogsController(IRepository<Catalog> repository)
        {
            _repository = repository;
        }

        // GET: api/catalogs
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var catalogs = await _repository.GetAllAsync();
            return Ok(catalogs);
        }

        // GET: api/catalogs/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var catalog = await _repository.GetByIdAsync(id);
            if (catalog == null)
                return NotFound($"Catalog with id {id} not found");

            return Ok(catalog);
        }

        // POST: api/catalogs
        [HttpPost]
        public async Task<IActionResult> Create(Catalog catalog)
        {
            await _repository.AddAsync(catalog);
            return CreatedAtAction(nameof(GetById), new { id = catalog.Id }, catalog);
        }

        // PUT: api/catalogs/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Catalog catalog)
        {
            if (id != catalog.Id)
                return BadRequest("ID mismatch");

            await _repository.UpdateAsync(catalog);
            return NoContent();
        }

        // DELETE: api/catalogs/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
