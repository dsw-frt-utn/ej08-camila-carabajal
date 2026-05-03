using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema3
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copia = originalValue;

            copia++;

            Product productoCopia = product;

            productoCopia.ChangeDescription("Producto Modificado");

            return $"{originalValue}-{copia}-{product.Description}";
        }
    }
}