using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema2
{
    public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
    {
        var sale = new
        {
            Code = productCode,
            Description = productDescription,
            Quantity = quantity,
            Total = quantity > 0 ? quantity * unitPrice : 0
        };

        return $"{sale.Code}-{sale.Description}-{sale.Total}";
    }
}
}
