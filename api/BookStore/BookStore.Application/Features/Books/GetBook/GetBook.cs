using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookStore.Application.Features.Books.GetBook;

public static class GetBook
{
    [RequestType(Name = "Get Book")]
    public class Query : SingleEntityRequest<int, Response>
    { }

    public class Response : SingleEntityResponse<Book>
    { }

    public class Validator : SingleEntityRequestValidator<Query, int, Response>
    {
        public override void CreateRulesForId()
        {
            RuleFor(q => q.EntityId)
                .GreaterThan(0).WithMessage("Book ID is required and must be 1 or higher for retrieval.");
        }
    }

    public class Handler(ILogger<Handler> logger, IBookRepository bookRepository, IValidator<Query> validator) : BaseHandler<Query, Response>(logger)
    {
        private readonly IBookRepository bookRepo = bookRepository;

        public override async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            => await HandleSingleEntityQueryAsync<Query, Response, Book, int>(
                request, 
                validator, 
                HttpStatusCode.OK, 
                $"Book with the ID of \"{request.EntityId}\" was not found.", 
                async (request) =>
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
