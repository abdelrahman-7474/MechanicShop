using Domain.Comman.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Identity;

public static class RefreshTokenErrors
{
    public static readonly Error RequiredToken =  Error.Validation("RefreshToken_Token_Required", "Token Value is Required .");

    public static readonly Error IdRequired =
            Error.Validation("RefreshToken_Id_Required", "Refresh token ID is required.");
    public static readonly Error UserIdRequired =
        Error.Validation("RefreshToken_UserId_Required", "User ID is required.");

    public static readonly Error ExpiryInvalid =
        Error.Validation("RefreshToken_Expiry_Invalid", "Expiry must be in the future.");

}
