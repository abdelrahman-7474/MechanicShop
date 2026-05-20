using Domain.Comman.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Comman.Result.Abstration;
// we make it only get no set to avoid developers   change the value -> result.IsSuccess = true; // State corruption!
// we use first interface for commands not fro Queries 
public interface IResult
{
    List<Error>? Errors { get; }
    bool IsSuccess { get; }
}
//this interface will be used for return values for Queries 
public interface IResult<out TValue> : IResult
{
    TValue? Value { get; }
}
