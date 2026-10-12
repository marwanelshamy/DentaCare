namespace DentaCare.Web.Models.Common;

/// <summary>
/// Result of a service operation. Used for EXPECTED failures (slot taken, not found)
/// so we do not throw exceptions for normal business situations.
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; protected set; }
    public string? ErrorCode { get; protected set; }
    public string? ErrorMessage { get; protected set; }

    public static ServiceResult Success() => new() { Succeeded = true };

    public static ServiceResult Failure(string errorCode, string errorMessage) =>
        new() { Succeeded = false, ErrorCode = errorCode, ErrorMessage = errorMessage };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data };

    public new static ServiceResult<T> Failure(string errorCode, string errorMessage) =>
        new() { Succeeded = false, ErrorCode = errorCode, ErrorMessage = errorMessage };
}
