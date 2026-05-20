using Domain.Comman.Result;
using System;
using System.Collections.Generic;
using System.Text;
namespace Domain.Identity;

public sealed class RefreshToken: AuditableEntity
{
    public string? Token { get; } 
    public string? UserID { get;   }

    public DateTimeOffset DateTimeOffset { get; }

    public RefreshToken(Guid id , string? token, string? userID, DateTimeOffset dateTimeOffset) : base(id)
    {
        Token = token;
        UserID = userID;
        DateTimeOffset = dateTimeOffset;
    }

    public RefreshToken() : base()
    {

    }

    public static Result<RefreshToken> Create(Guid id , string? token, string? userID, DateTimeOffset dateTimeOffset)
    {

        if (string.IsNullOrEmpty(token))
            return RefreshTokenErrors.RequiredToken;
        if (string.IsNullOrEmpty(userID))
            return RefreshTokenErrors.UserIdRequired;
        if (id==Guid.Empty)
            return RefreshTokenErrors.IdRequired;

        if (dateTimeOffset <= DateTime.UtcNow)
        {
            return RefreshTokenErrors.ExpiryInvalid;
        }


        return new RefreshToken(id, token, userID, dateTimeOffset);
    }

}
