namespace mBookStore.Services.BooksApi.Model.Dto
{
    public class ResponseDto<T>
    {
        public bool IsSuccess { get; set; } = true;
        public string? Message { get; set; } = null;
        public T? Result { get; set; }

        public static ResponseDto<T> Success(T result, string? message = null) =>
           new() { IsSuccess = true, Result = result, Message = message };

        public static ResponseDto<T> Success(string? message = null) =>
            new() { IsSuccess = true, Message = message };

        public static ResponseDto<T> Fail(string message) =>
            new() { IsSuccess = false, Message = message };
    }
}
