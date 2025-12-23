using mBookStore.Services.BooksApi.Model.Dto;

namespace mBookStore.Services.BooksApi.Services.ICases
{
    public interface IBookService
    {
        public Task<ResponseDto<AddBookDto>> AddBookAsync(AddBookDto bookdto);

        public Task<ResponseDto<List<AddBookDto>>> GetAllBooksAsync();

        public Task<ResponseDto<AddBookDto>> GetBookByIdAsync(int id);

        public Task<ResponseDto<AddBookDto>> DeleteBookAsync(int id);

        public Task<ResponseDto<AddBookDto>> UpdateBookAsync(AddBookDto bookdto);

    }
}
