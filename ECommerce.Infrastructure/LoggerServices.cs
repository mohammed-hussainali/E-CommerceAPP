using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure
{
    internal class LoggerServices<T>(ILogger<T> logger) : IAppLogger<T> where T : class
    {
        public void LoginError(Exception exception, string message)
        {
            logger.LogError(exception, "{Message}", message);
        }

        public void LoginInformation(string message)
        {
            logger.LogInformation("{Message}", message);
        }

        public void LoginWarning(string message)
        {
            logger.LogWarning("{Message}", message);

        }
    }
}
