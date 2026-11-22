using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Books.Entities;
using BookStore.Domain.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BookStore.Application.Features.Books.CreateBook;

public static class CreateBook
{
    [RequestType(Name = "Create Book")]
    public class Command : BaseRequest<Response>
    {
        public Book Book { get; set; } = new();
    }

    public class Response : BaseResponse
    { }

    public class Handler(IUnitOfWork unitOfWork) : BaseHandler<Command, Response>
    {
        public IUnitOfWork uow = unitOfWork;

        public override async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            => await HandleCommandAsync(
                request,
                HttpStatusCode.Created,
                async (request) =>
                {
                    await uow.Books.CreateAsync(request.Book);

                    await uow.CommitAsync();

                    return null; // Return null response to indicate command executed successfully.
                });
    }
}

[ApiController]
[Route("api/books")]
public class CreateBookController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateBook.Command request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}