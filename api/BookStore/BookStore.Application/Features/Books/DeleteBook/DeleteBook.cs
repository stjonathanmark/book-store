using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Data;
using BookStore.Domain.Data.Repositories;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BookStore.Application.Features.Books.DeleteBook;

public static class DeleteBook
{
    [RequestType(Name = "Delete Book")]
    public class Command : SingleEntityRequest<int, Response>
    { }

    public class Response : BaseResponse
    { }

    public class Handler(IUnitOfWork unitOfWork) : IRequestHandler<Command, Response>
    {
        public IUnitOfWork uow = unitOfWork;

        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            try
            {
                var status = await uow.Books.DeleteAsync(request.EntityId);

                if (status == DeletionStatus.NotFound)
                    return new() { 
                        HttpCode = (int)HttpStatusCode.NotFound, 
                        Successful = false, 
                        Message = $"Book requested for deletion with an ID of \"{request.EntityId}\" was not found." 
                    };

                if (status == DeletionStatus.NotDeleted)
                    throw new ApplicationException($"An unknown error has prevented the book with the ID of \"{request.EntityId}\" from being deleted.");

                await uow.CommitAsync();

                return new()
                {
                    HttpCode = (int)HttpStatusCode.OK,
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
public class DeleteBookController(ISender sender) : ControllerBase
{
    [HttpDelete("{entityId}")]
    public async Task<IActionResult> Delete([FromRoute] DeleteBook.Command request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}