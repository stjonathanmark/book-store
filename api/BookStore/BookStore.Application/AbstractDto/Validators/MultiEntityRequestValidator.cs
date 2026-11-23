using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using FluentValidation;

namespace BookStore.Application.AbstractDto.Validators
{
    public abstract class MultiEntityRequestValidator<TRequest, TResponse> : AbstractValidator<TRequest>
        where TRequest : MultiEntityRequest<TResponse>
        where TResponse : BaseResponse
    {
        public MultiEntityRequestValidator()
        {
            RuleFor(req => req.PageNumber)
                .NotNull().WithMessage("Page number is required.")
                .GreaterThan(0).WithMessage("Page number must be 1 or higher.");

            RuleFor(req => req.PageSize)
                .NotNull().WithMessage("Page size is required.")
                .GreaterThan(0).WithMessage("Page size must be 1 or higher.");
        }
    }
}
