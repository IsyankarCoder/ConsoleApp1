using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace ConsoleApp1
{
    public class FooService : IFooService
    {

        public readonly ILogger<FooService> _logger;
        public FooService(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<FooService>();
        }

        public void DoSomething(int number)
        {
            _logger.LogInformation($"Doing something with number: {number}");
        }
    }
}
