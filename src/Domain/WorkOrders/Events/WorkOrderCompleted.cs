using Domain.Comman;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.WorkOrders.Events;

public sealed class WorkOrderCompleted : DomainEvent
{
    public Guid WorkOrderId { get; set; }
}