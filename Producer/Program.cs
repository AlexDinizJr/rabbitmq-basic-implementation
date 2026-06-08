using System;
using System.Text;
using RabbitMQ.Client;

namespace Producer
{
    class Program
    {
        static void Main(string[] args)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using (var connection = factory.CreateConnectionAsync())
            using (var channel = connection.Result.CreateChannelAsync())

            {
                channel.Result.QueueDeclareAsync(
                                     queue: "letterbox",
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                var message = "Hello World!";

                var body = Encoding.UTF8.GetBytes(message);

                channel.Result.BasicPublishAsync(
                                    exchange: "",
                                    routingKey: "letterbox",
                                    body: body
                                );
                                
                Console.WriteLine(" Sent {0}", message);
            }

            Console.WriteLine("Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}