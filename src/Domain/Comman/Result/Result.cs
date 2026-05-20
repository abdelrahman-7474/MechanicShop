using Domain.Comman.Abstractions;
using Domain.Comman.Result.Abstration;


namespace Domain.Comman.Result;

// this will be returned by commands 
// Result<Update>
// Result<Delete>
// return  result.Update
public readonly record struct Update;
public readonly record struct Delete;
public readonly record struct Create;
public readonly record struct Success;

// this will be used as continer to make them all in one place and make it more readable when we return them from commands

public static class  Result
{
    public static Success success => default;
    public static Update update => default;
    public static Delete delete => default;
    public static Create create => default;
}

public sealed class Result<TValue> : IResult<TValue>
{
    private readonly TValue? _value = default;

    private readonly List<Error>? _errors = null;

    public bool IsSuccess { get; }

    public bool IsError => !IsSuccess;

    public List<Error> Errors => IsSuccess? [] : _errors;
    public TValue Value => IsSuccess ? _value : default;

    public Error TopError => (_errors?.Count > 0) ? _errors[0] : default;


    public Result(Error error)
    {
        _errors = [error];
        IsSuccess=false;
    }

    public Result(List<Error> errors)
    {
        if (errors == null || errors.Count == 0)
        {
            throw new ArgumentException("Errors cannot be null or empty for a failed result.", nameof(errors));
        }

        _errors = errors;
        IsSuccess = false;

    }

    public Result(TValue value)
    {
        if(value is null)
        {
            throw new ArgumentNullException(nameof(value), "Value cannot be null for a successful result.");
        }
        _value = value;
        IsSuccess = true;
    }

    public static implicit operator Result<TValue>(TValue value) => new Result<TValue>(value);

    public static implicit operator Result<TValue>(Error error) => new Result<TValue>(error);   

    public static implicit operator Result<TValue>(List<Error> errors) => new Result<TValue>(errors);

    public TNextValue Match<TNextValue>(Func<TValue, TNextValue> onValue, Func<List<Error>, TNextValue> onError)
        => IsSuccess ? onValue(Value) : onError(Errors);
}
