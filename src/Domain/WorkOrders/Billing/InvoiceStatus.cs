using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.WorkOrders.Billing;

public enum InvoiceStatus
{
    Unpaid = 0,
    Paid = 1,
    Refunded = 2
}
