namespace BookStore.Application.AbstractDto.Responses;

public class BaseResponse 
{
    public BaseResponse() { }

    public BaseResponse(bool successful, string message = "", Dictionary<string, string>? data = null)
    {
        Successful = successful;
        Message = message;
        Data = data ?? [];
    }

    protected BaseResponse(BaseResponse response)
    {
        Successful = response.Successful;
        Message = response.Message;
        Data = response.Data;
    }

    public int HttpCode { get; set; }

    public bool Successful { get; set; }

    public string Message { get; set; } = string.Empty;

    public Dictionary<string, string> Data { get; set; } = [];
}
