using AutoMapper;
using mBookStore.Services.BooksApi.Data;
using mBookStore.Services.BooksApi.Model;
using mBookStore.Services.BooksApi.Model.Dto;
using mBookStore.Services.BooksApi.Services.ICases;
using Microsoft.EntityFrameworkCore;

namespace mBookStore.Services.BooksApi.Services.Infrastructure
{
    public class BookServiice : IBookService
    {
        private readonly BooksDbContext _context;
        private readonly IMapper _mapper;
        public ResponseDto<AddBookDto> _responseDto = new ResponseDto<AddBookDto>();
        public BookServiice(BooksDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ResponseDto<AddBookDto>> AddBookAsync(AddBookDto bookdto)
        {
            try
            {
                var book = _mapper.Map<Book>(bookdto);
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                return ResponseDto<AddBookDto>.Success(_mapper.Map<AddBookDto>(book),"Book Added Successfully");
            }
            catch (Exception ex)
            {
                return ResponseDto<AddBookDto>.Fail("Error adding book: " + ex.Message);
            }
        }

        public async Task<ResponseDto<List<AddBookDto>>> GetAllBooksAsync()
        {
            try
            {
                var books = await _context.Books.ToListAsync();
                var result = _mapper.Map<List<AddBookDto>>(books);
                return ResponseDto<List<AddBookDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return ResponseDto<List<AddBookDto>>.Fail("Error retrieving books: " + ex.Message);
            }
        }

        public async Task<ResponseDto<AddBookDto>> GetBookByIdAsync(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null) return ResponseDto<AddBookDto>.Fail("Book not found");
                return ResponseDto<AddBookDto>.Success(_mapper.Map<AddBookDto>(book));
            }
            catch (Exception ex)
            {
                return ResponseDto<AddBookDto>.Fail("Error retrieving book: " + ex.Message);
            }
        }

        public async Task<ResponseDto<AddBookDto>> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null) return ResponseDto<AddBookDto>.Fail("Book not found");
               
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                return ResponseDto<AddBookDto>.Success("Book deleted successfully");
            }
            catch (Exception ex)
            {
                
                return ResponseDto<AddBookDto>.Fail("Error Deleting the book"+ ex.Message);
            }
        }

        public async Task<ResponseDto<AddBookDto>> UpdateBookAsync(AddBookDto bookdto)
        {
            try
            {
                var existingBook = await _context.Books.FindAsync(bookdto.Id);
                if (existingBook == null) return ResponseDto<AddBookDto>.Fail("Book not found");
              
                var updatedBook = _mapper.Map<Book>(bookdto);
                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.Genre = updatedBook.Genre;
                existingBook.Publisher = updatedBook.Publisher;
                existingBook.ISBN = updatedBook.ISBN;
                existingBook.Language = updatedBook.Language;
                existingBook.Brand = updatedBook.Brand;
                existingBook.Price = updatedBook.Price;
                existingBook.CoverImageUrl = updatedBook.CoverImageUrl;
                existingBook.ContentUrl = updatedBook.ContentUrl;
                existingBook.Content = updatedBook.Content;
                existingBook.publicationDate = updatedBook.publicationDate;
                existingBook.Edition = updatedBook.Edition;
                existingBook.Pages = updatedBook.Pages;
                existingBook.availability = updatedBook.availability;
                existingBook.Format = updatedBook.Format;
                existingBook.SubTitle = updatedBook.SubTitle;
                existingBook.Description = updatedBook.Description;
                existingBook.Vector = updatedBook.Vector;
                await _context.SaveChangesAsync();
                
                return ResponseDto<AddBookDto>.Success("Book Updated Successfully");
            }
            catch (Exception ex)
            {
                return ResponseDto<AddBookDto>.Fail("Error updating book: " + ex.Message);
            }
        }

       
    }
}
