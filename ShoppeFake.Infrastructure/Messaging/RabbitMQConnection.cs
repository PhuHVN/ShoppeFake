using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppeFake.Infrastructure.Messaging
{
    public class RabbitMQConnection 
    {
        private readonly IConfiguration _config;
        
        public RabbitMQConnection(IConfiguration config)
        {
            _config = config;
        }
        
        public  async Task<IConnection> CreateAsync()
        { 
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                Port = 5672,
                UserName = _config["RabbitMQ:Username"],
                Password = _config["RabbitMQ:Password"]
            };
            return await factory.CreateConnectionAsync();
        }
    }
}
