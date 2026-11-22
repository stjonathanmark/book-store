using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BookStore.Application.Features.Books.GetBook;

public static class GetBook
{
    [RequestType(Name = "Get Book")]
    public class Query : SingleEntityRequest<int, Response>
    { }

    public class Response : SingleEntityResponse<Book>
    { }

    public class Hnadler(IBookRepository bookRepository) : IRequestHandler<Query, Response>
    {
        private readonly IBookRepository bookRepo = bookRepository;

        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var book = await bookRepo.GetAsync(request.EntityId);

                if (book is null) 
                    return new() { 
                        HttpCode = (int)HttpStatusCode.NotFound, 
                        Successful = false, 
                        Message = $"Book with the ID of \"{request.EntityId}\" was not found." 
                    };

                return new()
                {
                    HttpCode = (int)HttpStatusCode.OK,
                    Entity = book,
                    Successful = true,
                    Message = request.DefaultSuccessMessage
                };
            }
            catch (Exception ex)
            {
                return new()
                {
                    HttpCode = (int)HttpStatusCode.InternalServerError,
                    Successful = false,
                    Message = ex is ApplicationException ? ex.Message : request.DefaultErrorMessage
                };
            }
        }
    }
}

[ApiController]
[Route("api/books")]
public class GetBookController(ISender sender) : ControllerBase
{
    [HttpGet("{entityId}")]
    public async Task<IActionResult> GetAllBooks([FromRoute] GetBook.Query request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}
