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

    public class Handler(IBookRepository bookRepository) : BaseHandler<Query, Response>
    {
        private readonly IBookRepository bookRepo = bookRepository;

        public override async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            => await HandleSingleEntityQueryAsync<Query, Response, Book, int>(request, HttpStatusCode.OK, $"Book with the ID of \"{request.EntityId}\" was not found.", async (request) =>
            {
                return await bookRepo.GetAsync(request.EntityId);
            });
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
