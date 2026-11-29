using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Books.Entities;
using BookStore.Domain.Data;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(cmd => cmd.Book)
                .NotNull()
                .WithMessage("Title, Authors, ISBN, and Open Library Key are required for book creation.");

            RuleFor(cmd => cmd.Book.Title)
                .NotEmpty()
                .WithMessage("Title is required.");

            RuleFor(cmd => cmd.Book.Author)
                .NotEmpty()
                .WithMessage("Author is required.");

            RuleFor(cmd => cmd.Book.Isbn)
                .NotEmpty()
                .WithMessage("ISBN is required.");

            RuleFor(cmd => cmd.Book.OpenLibraryKey)
                .NotEmpty()
                .WithMessage("Open Library Key is required.");

            RuleFor(cmd => cmd.Book.Genre)
                .NotNull().WithMessage("Genre is required");

            RuleFor(cmd => cmd.Book.Price)
                .NotNull().WithMessage("Price is required")
                .GreaterThan(0) .WithMessage("Price must be more than $0.00");
        }
    }

    public class Handler(ILogger<Handler> logger, IUnitOfWork unitOfWork, IValidator<Command> validator) : BaseHandler<Command, Response>(logger)
    {
        public IUnitOfWork uow = unitOfWork;

        public override async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            => await HandleCommandAsync(
                request,
                validator,
                HttpStatusCode.Created,
                async (request) =>
                {
                    if (await uow.Books.NumberOfBooksWithOpenLibaryKey(request.Book.OpenLibraryKey) > 0)
                        return new Response()
                        {
                            HttpCode = (int)HttpStatusCode.BadRequest,
                            Successful = false,
                            Message = $"The book \"{request.Book.Title}\" already exists in the book store. Please choose another book to add."
                        };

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