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
    public class Command : BaseRequest<Response>
    {
        public Book Book { get; set; } = new();
    }

    public class Response : BaseResponse
    { }

    public class Handler(IUnitOfWork unitOfWork) : IRequestHandler<Command, Response>
    {
        public IUnitOfWork uow = unitOfWork;

        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            try
            {
                uow.Books.Update(request.Book);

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
public class UpdateBookController(ISender sender) : ControllerBase
{
    [HttpPut]
    public async Task<IActionResult> Update(UpdateBook.Command request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}