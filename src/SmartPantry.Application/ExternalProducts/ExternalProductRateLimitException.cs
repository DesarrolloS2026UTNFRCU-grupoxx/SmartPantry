using System;

namespace SmartPantryApp.ExternalProducts;

public class ExternalProductRateLimitException : Exception
{
    public ExternalProductRateLimitException()
        : base("El proveedor limitó temporalmente las consultas.")
    {
    }
}

// aviso de que el proveedor limitó temporalmente las consultas.