using AutoMapper;
using mBookStore.Services.BooksApi.Model;
using mBookStore.Services.BooksApi.Model.Dto;

namespace mBookStore.Services.BooksApi.Mapper
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<Book, AddBookDto>().ReverseMap();
            CreateMap<AddBookDto, Book>();
        }
    }
}
