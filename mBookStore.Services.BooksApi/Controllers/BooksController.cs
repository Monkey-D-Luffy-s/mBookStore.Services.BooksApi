using mBookStore.Services.BooksApi.Model.Dto;
using mBookStore.Services.BooksApi.Services.ICases;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace mBookStore.Services.BooksApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _bookService.GetAllBooksAsync();
            if(!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var response = await _bookService.GetBookByIdAsync(id);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] AddBookDto bookDto)
        {
            var response = await _bookService.AddBookAsync(bookDto);
            if (!response.IsSuccess) return BadRequest(response);

            return CreatedAtAction(nameof(GetBook), new { id = response.Result.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id,[FromBody] AddBookDto bookDto)
        {
            if (id != bookDto.Id)
            {
                return BadRequest("ID mismatch between URL and Body");
            }
            var response = await _bookService.UpdateBookAsync(bookDto);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var response = await _bookService.DeleteBookAsync(id);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);

        }
    }
}
