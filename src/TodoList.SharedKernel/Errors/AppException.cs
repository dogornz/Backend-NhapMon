namespace TodoList.SharedKernel.Errors;

public class AppException(
    int statusCode,
    string code,
    string message,
    IReadOnlyDictionary<string, string[]>? errors = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Code { get; } = code;
    public IReadOnlyDictionary<string, string[]>? Errors { get; } = errors;
}

public sealed class NotFoundException(string message = "Không tìm thấy dữ liệu.")
    : AppException(404, "NOT_FOUND", message);

public sealed class ConflictException(
    string message,
    string code = "CONFLICT")
    : AppException(409, code, message);

public sealed class ForbiddenException(string message = "Bạn không có quyền thực hiện thao tác này.")
    : AppException(403, "FORBIDDEN", message);

public sealed class ValidationException(
    string message,
    IReadOnlyDictionary<string, string[]> errors)
    : AppException(400, "VALIDATION_ERROR", message, errors);
