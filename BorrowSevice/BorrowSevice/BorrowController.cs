using LibrarySOA.BorrowService.Contracts;
using LibrarySOA.BorrowService.Contracts.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySOA.BorrowService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _borrowService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var borrow = await _borrowService.GetByIdAsync(id);
            return borrow == null ? NotFound() : Ok(borrow);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Borrow borrow)
        {
            var created = await _borrowService.CreateAsync(borrow);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Borrow borrow)
        {
            var updated = await _borrowService.UpdateAsync(id, borrow);
            return updated == null ? NotFound() : Ok(updated);
        }

        /*[HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _borrowService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }*/
    }
}
