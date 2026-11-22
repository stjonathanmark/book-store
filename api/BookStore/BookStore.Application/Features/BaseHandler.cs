using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.Paging;
using MediatR;
using System.Net;

namespace BookStore.Application.Features
{
    public abstract class BaseHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : BaseRequest<TResponse>
        where TResponse : BaseResponse, new()
    {
        public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);

        public async Task<TSingleEntityResponse> HandleSingleEntityQueryAsync<TSingleEntityRequest, TSingleEntityResponse, TEntity, TId>(TSingleEntityRequest request, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TSingleEntityRequest, Task<TEntity?>> query)
            where TId : IEquatable<TId>
            where TEntity : class
            where TSingleEntityRequest : SingleEntityRequest<TId, TSingleEntityResponse>
            where TSingleEntityResponse : SingleEntityResponse<TEntity>, new()
            => await HandleRequestAsync<TSingleEntityRequest, TSingleEntityResponse>(
                request, 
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

        public async Task<TMultiEntityResponse> HandleMultiEntityQueryAsync<TMultiEntityRequest, TMultiEntityResponse, TEntity>(TMultiEntityRequest request, HttpStatusCode successfulHttpCode, Func<TMultiEntityRequest, Task<(int, List<TEntity>)>> query)
            where TEntity : class
            where TMultiEntityRequest : MultiEntityRequest<TMultiEntityResponse>
            where TMultiEntityResponse : MultiEntityResponse<TEntity>, new()
            => await HandleRequestAsync<TMultiEntityRequest, TMultiEntityResponse>(
                request, 
                successfulHttpCode, 
                async (request) =>
                {
                    (int EntitiesFound, List<TEntity> Entities) result = await query(request);

                    var pagingInfo = new Pager(result.EntitiesFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks);

                    if (request.PageNumber > pagingInfo.PageCount)
                        return new()
                        {
                            HttpCode = (int)HttpStatusCode.BadRequest,
                            Successful = false,
                            Message = $"The page number requested ({request.PageNumber}) exceeds the number of pages ({pagingInfo.PageCount}) available."
                        };

                    return new()
                    {
                        Entities = result.Entities,
                        PagingInfo = new Pager(result.EntitiesFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks)
                    };
                });


        public async Task<TResponse> HandleSingleEntityCommandAsync<TSingleEntityRequest, TEntity, TId>(TSingleEntityRequest request, HttpStatusCode successfulHttpCode, string notFoundMessage, Func<TId, Task<TEntity?>> getEntityForCommand,  Func<TSingleEntityRequest, TEntity, Task> command)
            where TId : IEquatable<TId>
            where TEntity : class
            where TSingleEntityRequest : SingleEntityRequest<TId, TResponse>
            => await HandleRequestAsync<TSingleEntityRequest, TResponse>(
                request, 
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

        public async Task<TResponse> HandleCommandAsync(TRequest request, HttpStatusCode successfulHttpCode, Func<TRequest, Task<TResponse?>> command)
            => await HandleRequestAsync(
                request, 
                successfulHttpCode, 
                async (request) =>
                {
                    return await command(request) ?? new();
                });

        private async Task<TBaseResponse> HandleRequestAsync<TBaseRequest, TBaseResponse>(TBaseRequest request, HttpStatusCode successfulHttpCode, Func<TBaseRequest, Task<TBaseResponse>> func)
            where TBaseRequest : BaseRequest<TBaseResponse>
            where TBaseResponse : BaseResponse, new()
        {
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
                    Message = ex is ApplicationException ? ex.Message : request.DefaultErrorMessage
                };
            }
        }
    }
}
