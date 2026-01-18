using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

const string AmqpUri = "amqp://backoffice:backoffice@localhost:5672";
const string ExchangeName = "webappExchange";
const string QueueName = "backOfficeQueue";

var factory = new ConnectionFactory
{
    Uri = new Uri(AmqpUri)
};

var connection = await factory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: QueueName,
    durable: true,
    exclusive: false,
    autoDelete: false
);

var headers = new Dictionary<string, object?>
{
    { "subject", "tour" },
    { "action", "booked" },
    { "x-match", "any" }
};

await channel.QueueBindAsync(
    queue: QueueName,
    exchange: ExchangeName,
    routingKey: "",
    arguments: headers
);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, eventArgs) =>
{
    var body = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

    var subject =
        eventArgs.BasicProperties.Headers?.TryGetValue("subject", out var s) == true &&
        s is byte[] sb
            ? Encoding.UTF8.GetString(sb)
            : "unknown";

    var action =
        eventArgs.BasicProperties.Headers?.TryGetValue("action", out var a) == true &&
        a is byte[] ab
            ? Encoding.UTF8.GetString(ab)
            : "unknown";

    var userId = eventArgs.BasicProperties.UserId ?? "n/a";

    Console.WriteLine(
        $"[{DateTime.Now:HH:mm:ss}] user={userId} subject={subject} action={action} message={body}"
    );

    await Task.CompletedTask;
};

await channel.BasicConsumeAsync(
    queue: QueueName,
    autoAck: true,
    consumer: consumer
);

Console.WriteLine("BackOffice consumer running. Press ENTER to exit.");
Console.ReadLine();

await channel.CloseAsync();
await connection.CloseAsync();
