using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Consumer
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

                var consumer = new AsyncEventingBasicConsumer(channel.Result);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    Console.WriteLine(" [x] Received {0}", message);
                };

                channel.Result.BasicConsumeAsync(queue: "letterbox",
                                            autoAck: true,
                                            consumer: consumer);
                
                Console.ReadKey();
                            
            }

            Console.WriteLine("Exiting...");
        }
    }
}