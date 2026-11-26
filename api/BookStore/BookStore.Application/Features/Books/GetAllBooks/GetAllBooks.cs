using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Application.Data;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookStore.Application.Features.Books.GetAllBooks;

public static class GetAllBooks
{
    public static class ColumnNames
    {
        public const string Author = "Author";

        public const string Title = "Title";

        public const string Isbn = "Isbn";

        public const string OpenLibraryKey = "OpenLibraryKey";

        public const string Year = "Year";

        public const string Price = "Price";

        public const string Stock = "Stock";

        public const string Genre = "Genre";
    }

    [RequestType(Name = "Get All Books")]
    public class Query : MultiEntityRequest<Response>
    {
        public Query()
        {
            AddOrderBy(ColumnNames.Title, OrderByDirection.Ascending);
        }

        public Genre? Genre { get; set; }

        private void AddFilterForColumn<T>(T value, string columnName) {
            if (value is not null)
            {
                var op = FilterOperators[columnName];
                var comparisonOp = GetComparisonOperator(op);
                AddFilter(
                    filters.Count > 0
                        ? op == "notContains" 
                            ? LogicalOperator.AND_NOT 
                            : LogicalOperator.AND
                        : op == "notContains" 
                            ? LogicalOperator.NOT 
                            : LogicalOperator.None,
                    columnName,
                    comparisonOp,
                    value
                );
            }
        }

        protected override void UpdateFilters()
        {
            AddFilterForColumn<int?>(Genre is not null ? (int)Genre : null, ColumnNames.Genre);
        }
    }

    public class Response : MultiEntityResponse<Book>
    { }

    public class Validator : MultiEntityRequestValidator<Query, Response>
    {
        public Validator()
        { }
    }

    public class Handler(ILogger<Handler> logger, IBookRepository bookRepository, IValidator<Query> validator) : BaseHandler<Query, Response>(logger)
    {
        private readonly IBookRepository bookRepo = bookRepository;

        public override async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            => await HandleMultiEntityQueryAsync<Query, Response, Book>(
                request,
                validator,
                HttpStatusCode.OK,
                async (request) =>
                {
                    var books = await bookRepo.GetAsync(request.Filter, request.OrderBy, request.PageNumber, request.PageSize);

                    return (bookRepo.EntitiesFound, books);
                });
    }
}

[ApiController]
[Route("api/books")]
public class GetAllBooksController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllBooks([FromQuery] GetAllBooks.Query request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}