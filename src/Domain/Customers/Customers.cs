using Domain.Comman.Result;
using Domain.Customers.vehicle;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain.Customers;

public  class Customer : AuditableEntity
{
    public string? Name { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }

    private readonly List<Vehicle> _vehicles = [];
    public IEnumerable<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Customer()
    { }

    private Customer(Guid id, string name, string phoneNumber, string email, List<Vehicle> vehicles)
        : base(id)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
        _vehicles = vehicles;
    }

    public static Result<Customer> Create(Guid id, string name, string phoneNumber, string email, List<Vehicle> vehicles)
    {
        if (string.IsNullOrEmpty(name))
            return CustomerErrors.NameRequired;
        if(string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            return CustomerErrors.InvalidPhoneNumber;
        if(string.IsNullOrWhiteSpace(email))
            return CustomerErrors.EmailRequired;
        try
        {
            _=new MailAddress(email);// Validate email format
        }
        catch (Exception)
        {
            return CustomerErrors.EmailInvalid;
        }

        return new Customer(id, name, phoneNumber, email, vehicles);

    }

    public  Result<Update> update(Guid id, string name, string phoneNumber, string email)
    {
        if (string.IsNullOrEmpty(name))
            return CustomerErrors.NameRequired;
        if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            return CustomerErrors.InvalidPhoneNumber;
        if (string.IsNullOrWhiteSpace(email))
            return CustomerErrors.EmailRequired;
        try
        {
            _ = new MailAddress(email);// Validate email format
        }
        catch (Exception)
        {
            return CustomerErrors.EmailInvalid;
        }

        Name = name;
        PhoneNumber= phoneNumber;
        Email= email;
        return Result.update;

    }

    // Additional methods for managing vehicles can be added here
    public Result<Update> updateVechiles(List<Vehicle> incomeVechiles)
    {
        // Remove vehicles that arenot in incomeVechiles 
        // remove function will remove one vechile match condation , remove all will remove all vechiles match condation
        _vehicles.RemoveAll(vechicle=> incomeVechiles.All(incomeVechile => incomeVechile.Id != vechicle.Id));// delete deleted cars 

        foreach (var vechicle in incomeVechiles)
        {
            var existingVechile = _vehicles.FirstOrDefault(v => v.Id == vechicle.Id);// if exist so update 
            if (existingVechile is null)
            {
                _vehicles.Add(vechicle);
            }
            else
            {
                // we make validate in update to check again my be developer change any thing 
                var existingVechileResult = existingVechile.Update(vechicle.Id, vechicle.Make, vechicle.Model, vechicle.Year, vechicle.LicensePlate);
                if (existingVechileResult.IsError)
                {
                    return existingVechileResult.Errors;
                }
            }

        }

        return Result.update;
    }



}
