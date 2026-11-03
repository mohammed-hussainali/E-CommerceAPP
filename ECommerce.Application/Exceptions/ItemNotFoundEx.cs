using System;

namespace ECommerce.Application.Exceptions;

public class ItemNotFoundEx : Exception
{
    public ItemNotFoundEx(string message) : base(message)
    {
    }
}
