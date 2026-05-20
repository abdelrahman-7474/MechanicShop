using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Comman.Abstractions;

public enum ErrorKind
{
    // The request conflicts with current state (e.g., trying to register an email that already exists).
    Conflict,

    // Input data failed business or syntax rules (e.g., invalid phone format, missing required field).
    Validation,

    // A requested resource was not found in the system (e.g., Car with ID 5 does not exist).
    NotFound,

    // An unhandled, critical system error occurred (e.g., database crashed, external API timed out).
    Unexpected,

    // User is not logged in or identity token is invalid/expired (authentication failed).
    Unauthorized,

    // User is logged in but lacks permission to perform this specific action or access this resource.
    Forbidden,

    // General, non-validation business logic failure (e.g., payment declined by the gateway).
    Failure
}
