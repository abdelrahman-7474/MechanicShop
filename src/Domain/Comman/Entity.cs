using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Comman;

public abstract class Entity
{
    public Guid Id { get; }

    private List<DomainEvent> _domainEvents = [];

    public IReadOnlyList<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // this constractr for entity framework and other tools that need a parameterless constructor to create instances of the entity.
    // entity at first create empty instance and then set the properties
    // var e = new Entity();
    // e.Id = new Guid();
    protected Entity() { }

    // used to make object for our domain and make sure that the id is not empty
    protected Entity(Guid id) { this.Id = id == Guid.Empty? new Guid():id ; }

    public void clearDomainEvents() { _domainEvents.Clear(); }

    public void AddDomainEvents(DomainEvent domainEvent) { _domainEvents.Add(domainEvent); }

    public void RemoveDomainEvents(DomainEvent domainEvent) { _domainEvents.Remove(domainEvent); }

}
