using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Domain.Books.Entities;
using BookStore.Domain.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookStore.Application.Features.Books.UpdateBook;

public static class UpdateBook
{
    [RequestType(Name = "Update Book")]
    public class Command : SingleEntityRequest<int, Response>
    {
        public Genre? Genre { get; set; }

        public decimal? Price { get; set; }

        public int? Stock { get; set; }
    }

    public class Response : BaseResponse
    { }

    public class Validator : SingleEntityRequestValidator<Command, int, Response>
    {
        public Validator()
        {
            RuleFor(cmd => cmd.Genre)
                .NotNull().WithMessage("Genre is required.");

            RuleFor(cmd => cmd.Price)
                .NotNull().WithMessage("Price is required.")
                .GreaterThan(0m).WithMessage("Price must be greater than $0.00.");
        }

        public override void CreateRulesForId()
        {
            RuleFor(cmd => cmd.EntityId)
                .GreaterThan(0).WithMessage("Book ID is required and must be 1 or higher for updating.");
        }
    }

    public class Handler(ILogger<Handler> logger, IUnitOfWork unitOfWork, IValidator<Command> validator) : BaseHandler<Command, Response>(logger)
    {
        public IUnitOfWork uow = unitOfWork;

        public override async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            => await HandleSingleEntityCommandAsync<Command, Book, int>(
                request,
                validator,
                HttpStatusCode.OK,
                $"Book requested for update with an ID of \"{request.EntityId}\" was not found.",
                uow.Books.GetAsync,
                async (request, book) =>
                {
                    book.Genre = request.Genre!.Value;
                    book.Price = request.Price!.Value;
                    book.Stock = request.Stock ?? book.Stock;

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