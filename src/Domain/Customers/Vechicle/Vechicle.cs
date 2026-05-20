using Domain.Comman.Result;
using Domain.Customers.vechicle;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Customers.vehicle;

public sealed class Vehicle : AuditableEntity 
{
    public Guid CustomerId { get; }
    public string Make { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public string LicensePlate { get; private set; }
    public Customer? Customer { get; set; }

    public string VehicleInfo => $"{Make} | {Model} | {Year}";


    private Vehicle()
    { }

    private Vehicle(Guid id, string make, string model, int year, string licensePlate) : base(id)
    {
        Make = make;
        Model = model;
        Year = year;
        LicensePlate = licensePlate;
    }

    public static Result<Vehicle> Create(Guid id, string make, string model, int year, string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(make))
        {
            return VechileErrors.MakeRequired;
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            return VechileErrors.ModelRequired;
        }

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            return VechileErrors.LicensePlateRequired;
        }

        if (year < 1886 || year > DateTime.UtcNow.Year)
        {
            return VechileErrors.YearInvalid;
        }

        return new Vehicle(id, make, model, year, licensePlate);
    }

    public  Result<Update> Update(Guid id, string make, string model, int year, string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(make))
        {
            return VechileErrors.MakeRequired;
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            return VechileErrors.ModelRequired;
        }

        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            return VechileErrors.LicensePlateRequired;
        }

        if (year < 1886 || year > DateTime.UtcNow.Year)
        {
            return VechileErrors.YearInvalid;
        }

        Make = make;
        Model = model;
        Year = year;
        LicensePlate = licensePlate;

        return Result.update;
    }
}
