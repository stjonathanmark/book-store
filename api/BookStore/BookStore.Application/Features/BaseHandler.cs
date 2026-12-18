using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.Paging;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookStore.Application.Features
{
    public abstract class BaseHandler<TRequest, TResponse>(ILogger logger) : IRequestHandler<TRequest, TResponse>
        where TRequest : BaseRequest<TResponse>
        where TResponse : BaseResponse, new()
    {
        public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);

        protected async Task<TSingleEntityResponse> HandleSingleEntityQueryAsync<TSingleEntityRequest, TSingleEntityResponse, TEntity, TId>(TSingleEntityRequest request, IValidator<TSingleEntityRequest> validator, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TSingleEntityRequest, Task<TEntity?>> query)
            where TId : IEquatable<TId>
            where TEntity : class
            where TSingleEntityRequest : SingleEntityRequest<TId, TSingleEntityResponse>
            where TSingleEntityResponse : SingleEntityResponse<TEntity>, new()
            => await HandleRequestAsync<TSingleEntityRequest, TSingleEntityResponse>(
                request, 
                validator,
                successfulHttpCode, 
                async (request) =>
                {
                    TEntity? entity = await query(request);

                    if (entity is null)
                        return new()
                        {
                            HttpCode = (int)HttpStatusCode.NotFound,
                            Successful = false,
                            Message = notFoundMessage
                        };

                    return new()
                    {
                        Entity = entity
                    };
                });

        protected async Task<TMultiEntityResponse> HandleMultiEntityQueryAsync<TMultiEntityRequest, TMultiEntityResponse, TEntity>(TMultiEntityRequest request, IValidator<TMultiEntityRequest> validator, HttpStatusCode successfulHttpCode, Func<TMultiEntityRequest, Task<(int, List<TEntity>)>> query)
            where TEntity : class
            where TMultiEntityRequest : MultiEntityRequest<TMultiEntityResponse>
            where TMultiEntityResponse : MultiEntityResponse<TEntity>, new()
            => await HandleRequestAsync<TMultiEntityRequest, TMultiEntityResponse>(
                request, 
                validator,
                successfulHttpCode, 
                async (request) =>
                {
                    (int entitiesFound, List<TEntity> entities) = await query(request);

                    var pagingInfo = entitiesFound > 0 
                        ? new Pager(entitiesFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks) 
                        : null;

                    if (entitiesFound > 0 && request.PageNumber > pagingInfo!.PageCount)
                        return new()
                        {
                            HttpCode = (int)HttpStatusCode.BadRequest,
                            Successful = false,
                            Message = $"The page number requested ({request.PageNumber}) exceeds the number of pages ({pagingInfo.PageCount}) available."
                        };

                    return new()
                    {
                        Entities = entities,
                        PagingInfo = pagingInfo
                    };
                });


        protected async Task<TResponse> HandleSingleEntityCommandAsync<TSingleEntityRequest, TEntity, TId>(TSingleEntityRequest request, IValidator<TSingleEntityRequest> validator, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TId, Task<TEntity?>> getEntityForCommand,  Func<TSingleEntityRequest, TEntity, Task> command)
            where TId : IEquatable<TId>
            where TEntity : class
            where TSingleEntityRequest : SingleEntityRequest<TId, TResponse>
            => await HandleRequestAsync<TSingleEntityRequest, TResponse>(
                request, 
                validator,
                successfulHttpCode, 
                async (request) =>
                {
                    TEntity? entity = await getEntityForCommand(request.EntityId);

                    if (entity is null)
                        return new()
                        {
                            HttpCode = (int)HttpStatusCode.NotFound,
                            Successful = false,
                            Message = notFoundMessage
                        };

                    await command(request, entity);

                    return new();
                });

        protected async Task<TResponse> HandleCommandAsync(TRequest request, IValidator<TRequest> validator, HttpStatusCode successfulHttpCode, Func<TRequest, Task<TResponse?>> command)
            => await HandleRequestAsync(
                request, 
                validator,
                successfulHttpCode, 
                async (request) =>
                {
                    return await command(request) ?? new();
                });

        protected async Task<TBaseResponse> HandleRequestAsync<TBaseRequest, TBaseResponse>(TBaseRequest request, IValidator<TBaseRequest>? validator, HttpStatusCode successfulHttpCode, Func<TBaseRequest, Task<TBaseResponse>> func)
            where TBaseRequest : BaseRequest<TBaseResponse>
            where TBaseResponse : BaseResponse, new()
        {
            try
            {
                logger.LogInformation("{RequestType} request handler has started.", request.Type);

                if (validator is not null)
                {
                    var result = validator?.Validate(request);

                    if (!result!.IsValid)
                    {
                        var multipleErrorsExists = result.Errors.Count > 1;

                        var validationErrRes = new TBaseResponse()
                        {
                            HttpCode = (int)HttpStatusCode.BadRequest,
                            Successful = false,
                            Message = $"{request.Type} request is not valid."
                        };

                        foreach (var error in result.Errors)
                            validationErrRes.Data.Add($"{error.PropertyName}-{error.ErrorCode}", error.ErrorMessage);

                        logger.LogError("{ValidationErrResMessage} Validation Errors: {@Data}", validationErrRes.Message, validationErrRes.Data);

                        return validationErrRes;
                    }
                }

                TBaseResponse response = await func(request);

                if (response.HttpCode != 0)
                {
                    logger.LogError(response.Message);
                    return response;
                }

                response.HttpCode = (int)successfulHttpCode;
                response.Successful = true;
                response.Message = request.DefaultSuccessMessage;

                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An exception has occurred in the {RequestType} request handler.", request.Type);

                var isAppEx = ex is ApplicationException;

                return new()
                {
                    HttpCode = (int)(isAppEx && ex.Data.Contains("HttpCode") ? (HttpStatusCode)ex.Data["HttpCode"]! : HttpStatusCode.InternalServerError),
                    Successful = false,
                    Message = isAppEx ? ex.Message : request.DefaultErrorMessage
                };
            }
            finally
            {
                logger.LogInformation("{RequestType} request handler has completed.", request.Type);
            }
        }
    }
}
