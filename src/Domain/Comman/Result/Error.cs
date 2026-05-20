using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Comman.Abstractions;

// struct instead of class :  to avoid Garbage Collector (GC) to clean it up later  and avoid save in heap , struct save in stack , class is too slow \
// readonly : Error will not change after created 
// record : record compared by value (the data inside them) , class compared by reference 
public readonly record struct Error
{
    public ErrorKind Kind { get; }
    public string Message { get; }
    public string Code { get; }
    public Error(ErrorKind kind, string message , string code )
    {
        Kind = kind;
        Message = message;
        Code = code;
    }

    // code = "Failure" 
    public static Error Failure(string code = nameof(Failure), string description = "General failure.")
          => new Error(ErrorKind.Failure, description, code);

    public static Error Unexpected(string code = nameof(Unexpected), string description = "Unexpected error.")
        => new Error(ErrorKind.Unexpected, description, code);

    public static Error Validation(string code = nameof(Validation), string description = "Validation error")
        => new Error(ErrorKind.Validation, description, code);

    public static Error Conflict(string code = nameof(Conflict), string description = "Conflict error")
        => new Error(ErrorKind.Conflict, description, code);

    public static Error NotFound(string code = nameof(NotFound), string description = "Not found error")
        => new Error(ErrorKind.NotFound, description, code);

    public static Error Unauthorized(string code = nameof(Unauthorized), string description = "Unauthorized error")
        => new Error(ErrorKind.Unauthorized, description, code);

    public static Error Forbidden(string code = nameof(Forbidden), string description = "Forbidden error")
        => new Error(ErrorKind.Forbidden, description, code);

    public static Error Create(int type, string code, string description)
        => new Error((ErrorKind)type, description, code);
}
