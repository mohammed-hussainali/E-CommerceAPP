using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Exceptions
{
    public class BusinessExceptions:Exception
    {
        public BusinessExceptions(string message):base(message) 
        {
            
        }
    }
}
