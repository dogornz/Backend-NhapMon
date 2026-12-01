namespace TodoList.SharedKernel.Errors;

public sealed record ApiErrorResponse
{
    public ApiErrorResponse(
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
    {
        Code = code;
        Message = message;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public string Code { get; init; }
    public string Message { get; init; }
    public IReadOnlyDictionary<string, string[]> Errors { get; init; }
}
