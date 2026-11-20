namespace BookStore.Application.AbstractDto.Requests;

public abstract class SingleEntityRequest<TId, TResponse> : BaseRequest<TResponse>
    where TId : IEquatable<TId>
{
    public TId EntityId { get; set; } = default!;
}
