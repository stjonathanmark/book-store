using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.Paging;
using FluentValidation;
using MediatR;
using System.Net;

namespace BookStore.Application.Features
{
    public abstract class BaseHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : BaseRequest<TResponse>
        where TResponse : BaseResponse, new()
    {
        public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);

        public async Task<TSingleEntityResponse> HandleSingleEntityQueryAsync<TSingleEntityRequest, TSingleEntityResponse, TEntity, TId>(TSingleEntityRequest request, IValidator<TSingleEntityRequest> validator, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TSingleEntityRequest, Task<TEntity?>> query)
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

        public async Task<TMultiEntityResponse> HandleMultiEntityQueryAsync<TMultiEntityRequest, TMultiEntityResponse, TEntity>(TMultiEntityRequest request, IValidator<TMultiEntityRequest> validator, HttpStatusCode successfulHttpCode, Func<TMultiEntityRequest, Task<(int, List<TEntity>)>> query)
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

                    var pagingInfo = new Pager(entitiesFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks);

                    if (request.PageNumber > pagingInfo.PageCount)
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


        public async Task<TResponse> HandleSingleEntityCommandAsync<TSingleEntityRequest, TEntity, TId>(TSingleEntityRequest request, IValidator<TSingleEntityRequest> validator, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TId, Task<TEntity?>> getEntityForCommand,  Func<TSingleEntityRequest, TEntity, Task> command)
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

        public async Task<TResponse> HandleCommandAsync(TRequest request, IValidator<TRequest> validator, HttpStatusCode successfulHttpCode, Func<TRequest, Task<TResponse?>> command)
            => await HandleRequestAsync(
                request, 
                validator,
                successfulHttpCode, 
                async (request) =>
                {
                    return await command(request) ?? new();
                });

        private static async Task<TBaseResponse> HandleRequestAsync<TBaseRequest, TBaseResponse>(TBaseRequest request, IValidator<TBaseRequest> validator, HttpStatusCode successfulHttpCode, Func<TBaseRequest, Task<TBaseResponse>> func)
            where TBaseRequest : BaseRequest<TBaseResponse>
            where TBaseResponse : BaseResponse, new()
        {
            var result = validator.Validate(request);

            if (!result.IsValid)
            {
                var multipleErrorsExists = result.Errors.Count > 1;

                var response = new TBaseResponse()
                {
                    HttpCode = (int)HttpStatusCode.BadRequest,
                    Successful = false,
                    Message = $"{(multipleErrorsExists ? "V" : "A v")}alidation error{(multipleErrorsExists ? "s have" : " has")} been found."
                };

                foreach (var error in result.Errors)
                    response.Data.Add($"{error.PropertyName}-{error.ErrorCode}", error.ErrorMessage);

                return response;
            }

            try
            {
                TBaseResponse response = await func(request);

                if (response.HttpCode != 0) return response;

                response.HttpCode = (int)successfulHttpCode;
                response.Successful = true;
                response.Message = request.DefaultSuccessMessage;

                return response;
            }
            catch (Exception ex)
            {
                var isAppEx = ex is ApplicationException;

                return new()
                {
                    HttpCode = (int)(isAppEx && ex.Data.Contains("HttpCode") ? (HttpStatusCode)ex.Data["HttpCode"]! : HttpStatusCode.InternalServerError),
                    Successful = false,
                    Message = isAppEx ? ex.Message : request.DefaultErrorMessage
                };
            }
        }
    }
}
