using System;

namespace SmartPantryApp.ExternalProducts;

public class ExternalProductServiceUnavailableException : Exception
{
    public ExternalProductServiceUnavailableException()
        : base("El proveedor de productos no está disponible.")
    {
    }

    public ExternalProductServiceUnavailableException(Exception innerException)
        : base("El proveedor de productos no está disponible.", innerException)
    {
    }
}

//esto es para que el AppServide sepa que el provedor este caido (si lo esta)