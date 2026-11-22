using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Books.Entities;
using BookStore.Domain.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BookStore.Application.Features.Books.UpdateBook;

public static class UpdateBook
{
    [RequestType(Name = "Update Book")]
    public class Command : SingleEntityRequest<int, Response>
    {
        public int Stock { get; set; }

        public decimal Price { get; set; }

        public Genre Genre { get; set; }
    }

    public class Response : BaseResponse
    { }
    
    public class Handler(IUnitOfWork unitOfWork) : BaseHandler<Command, Response>
    {
        public IUnitOfWork uow = unitOfWork;

        public override async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            => await HandleSingleEntityCommandAsync<Command, Book, int>(
                request,
                HttpStatusCode.OK,
                $"Book requested for update with an ID of \"{request.EntityId}\" was not found.",
                uow.Books.GetAsync,
                async (request, book) =>
                {
                    book.Genre = request.Genre;
                    book.Price = request.Price;
                    book.Stock = request.Stock;

                    await uow.CommitAsync();
                });
    }
}

[ApiController]
[Route("api/books")]
public class UpdateBookController(ISender sender) : ControllerBase
{
    [HttpPut("{entityId}")]
    public async Task<IActionResult> Update(int entityId, UpdateBook.Command request)
    {
        request.EntityId = entityId;

        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}