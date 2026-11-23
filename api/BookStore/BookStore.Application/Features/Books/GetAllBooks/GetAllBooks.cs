using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Application.Data;
using BookStore.Application.Paging;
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
    }

    [RequestType(Name = "Get All Books")]
    public class Query : MultiEntityRequest<Response>
    {
        public Query()
        {
            AddOrderBy(ColumnNames.Title, OrderByDirection.Ascending);
        }

        public string? Author { get; set; }

        public string? Title { get; set; }

        public string? Isbn { get; set; }

        public string? OpenLibraryKey { get; set; }

        public int? Year { get; set; }

        public int? StartYear { get; set; }

        public int? EndYear { get; set; }

        public int? Stock { get; set; }

        public int? LowestStock { get; set; }

        public int? HighestStock { get; set; }

        public decimal? Price { get; set; }

        public decimal? LowestPrice { get; set; }

        public decimal? HighestPrice { get; set; }

        protected override void UpdateFilters()
        {
            if (!string.IsNullOrWhiteSpace(Author))
                AddFilter(
                    ColumnNames.Author, // Column Name
                    ComparisonOperator.Like, // Comparison Operator
                    Author // Value
                );

            if (!string.IsNullOrWhiteSpace(Title))
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None,
                    ColumnNames.Title,
                    ComparisonOperator.Like,
                    Title
                );

            if (!string.IsNullOrWhiteSpace(Isbn))
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, // Logical Operator
                    ColumnNames.Isbn, // Column Name
                    ComparisonOperator.Like, // Comparison Operator
                    Isbn // Value
                );

            if (!string.IsNullOrWhiteSpace(OpenLibraryKey))
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                    ColumnNames.OpenLibraryKey, 
                    ComparisonOperator.Like, 
                    OpenLibraryKey
                );

            if (Year is not null)
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                    ColumnNames.Year, 
                    ComparisonOperator.Equal, 
                    Year
                );
            else
            {
                if (StartYear is not null && EndYear is not null)
                    AddFilter<IEnumerable<int?>>(
                        filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                        ColumnNames.Year, 
                        ComparisonOperator.Between, 
                        [StartYear, EndYear]
                    );
                else
                {
                    if (StartYear is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Year, 
                            ComparisonOperator.GreaterThanOrEqual, 
                            StartYear
                        );

                    if (EndYear is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Year, 
                            ComparisonOperator.LessThanOrEqual, 
                            EndYear
                        );
                }
            }

            if (Stock is not null)
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                    ColumnNames.Stock, 
                    ComparisonOperator.Equal, 
                    Stock
                );
            else
            {
                if (LowestStock is not null && HighestStock is not null)
                    AddFilter<IEnumerable<int?>>(
                        filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                        ColumnNames.Stock, 
                        ComparisonOperator.Between, 
                        [LowestStock, HighestStock]
                    );
                else
                {
                    if (LowestStock is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Stock, 
                            ComparisonOperator.GreaterThanOrEqual, 
                            LowestStock
                        );

                    if (HighestStock is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Stock, 
                            ComparisonOperator.LessThanOrEqual, 
                            HighestStock
                        );
                }
            }

            if (Price is not null)
                AddFilter(
                    filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                    ColumnNames.Price, 
                    ComparisonOperator.Equal, 
                    Price
                );
            else
            {
                if (LowestPrice is not null && HighestPrice is not null)
                    AddFilter<IEnumerable<decimal?>>(
                        filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                        ColumnNames.Price, 
                        ComparisonOperator.Between, 
                        [LowestPrice, HighestPrice]
                    );
                else
                {
                    if (LowestPrice is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Price, 
                            ComparisonOperator.GreaterThanOrEqual, 
                            LowestPrice
                        );

                    if (HighestPrice is not null)
                        AddFilter(
                            filters.Count > 0 ? LogicalOperator.AND : LogicalOperator.None, 
                            ColumnNames.Price,
                            ComparisonOperator.LessThanOrEqual,
                            HighestPrice
                        );
                }
            }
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
        //{
        //    try
        //    {
        //        var books = await bookRepo.GetAsync(request.Filter, request.OrderBy, request.PageNumber, request.PageSize);

        //        return new()
        //        {
        //            HttpCode = (int)HttpStatusCode.OK,
        //            Entities = books,
        //            Successful = true,
        //            Message = request.DefaultSuccessMessage,
        //            PagingInfo = new Pager(bookRepo.EntitiesFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks)
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return new()
        //        {
        //            HttpCode = (int)HttpStatusCode.InternalServerError,
        //            Successful = false,
        //            Message = ex is ApplicationException ? ex.Message : request.DefaultErrorMessage
        //        };
        //    }
        //}
    }
}

[ApiController]
[Route("api/books")]
public class GetAllBooksController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllBooks(GetAllBooks.Query request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}