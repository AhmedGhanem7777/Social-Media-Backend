using SocialMediaApp.Application.Abstraction.Results.Errors;
using System.Text.Json.Serialization;

namespace SocialMediaApp.Application.Abstraction.Results.Pattern;

public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        if ((isSuccess && error != null) || (!isSuccess && error == null))
            throw new InvalidOperationException();

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Error? Error { get; } = default!;

    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, null);
    public static Result Success() => new(true, null);
    public static Result Failure(Error error) => new(false, error);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);

}

public class Result<TValue> : Result
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    private readonly TValue? _data;

    protected internal Result(TValue? data, bool isSuccess, Error? error)
        : base(isSuccess, error)
    {
        _data = isSuccess ? data : default;
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TValue? Data => _data;
}