using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using FluentValidation;

namespace BookStore.Application.AbstractDto.Validators;

public abstract class SingleEntityRequestValidator<TRequest, TId, TResponse> : AbstractValidator<TRequest>
    where TId : IEquatable<TId>
    where TRequest : SingleEntityRequest<TId, TResponse>
    where TResponse : BaseResponse
{
    public SingleEntityRequestValidator()
    {
        CreateRulesForId();
    }

    public abstract void CreateRulesForId();
}
