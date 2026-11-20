using MediatR;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace BookStore.Application.AbstractDto.Requests;

public abstract class BaseRequest<TResponse> : IRequest<TResponse>
{
    public string Type
    {
        get { 
            var attributes = GetType().GetCustomAttributes(typeof(RequestTypeAttribute), true); return attributes.Length > 0 
                ? ((RequestTypeAttribute)attributes[0]).Name 
                : Regex.Replace(GetType().Name.Replace("Request", string.Empty), "(?<=[a-z])(?=[A-Z])", " ");
        }
    }   

    [JsonIgnore]
    public string DefaultErrorMessage => $"An error occurred while executing the {Type} request.";

    [JsonIgnore]
    public string DefaultSuccessMessage => $"The {Type} request was executed successfully.";
}
