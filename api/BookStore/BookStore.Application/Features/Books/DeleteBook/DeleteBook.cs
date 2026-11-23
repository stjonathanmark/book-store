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

namespace BookStore.Application.Features.Books.DeleteBook;

public static class DeleteBook
{
    [RequestType(Name = "Delete Book")]
    public class Command : SingleEntityRequest<int, Response>
    { }

    public class Response : BaseResponse
    { }

    public class Validator : SingleEntityRequestValidator<Command, int, Response>
    {
        public override void CreateRulesForId()
        {
            RuleFor(cmd => cmd.EntityId)
                .GreaterThan(0).WithMessage("Book ID is required and must be 1 or higher for deletion.");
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
                $"Book requested for deletion with an ID of \"{request.EntityId}\" was not found.",
                uow.Books.GetAsync,
                async (request, book) => 
                {
                    uow.Books.Delete(book);

                    await uow.CommitAsync();
                });
    }
}

[ApiController]
[Route("api/books")]
public class DeleteBookController(ISender sender) : ControllerBase
{
    [HttpDelete("{entityId}")]
    public async Task<IActionResult> Delete([FromRoute] DeleteBook.Command request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}