using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Interfaces
{
    public interface IAppLogger<T>
    {

        void LoginInformation(string message);
        void LoginWarning(string message);
        void LoginError(Exception exception, string message);
    }
}
