using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;

namespace ExploreCalifornia.WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        [HttpPost]
        [Route("Book")]
        public async Task<IActionResult> Book()
        {
            var tourname = Request.Form["tourname"].ToString() ?? string.Empty;
            var name     = Request.Form["name"].ToString() ?? string.Empty;
            var email    = Request.Form["email"].ToString() ?? string.Empty;
            var needsTransport = Request.Form["transport"] == "on";

            var message = $"{tourname};{name};{email}"; 

            var headers = new Dictionary<string, object?>
            {
                {"subject", "tour"},
                {"action", "booked"}
            };

            await SendMessage(message, headers);

            if(needsTransport)
            {
                var transportHeaders = new Dictionary<string, object?>
                {
                    {"subject", "transport"},
                    {"action", "booked"}
                };
                
                await SendMessage(message, transportHeaders);
            }

            return Redirect(
                $"/BookingConfirmed?tourname={Uri.EscapeDataString(tourname)}" +
                $"&name={Uri.EscapeDataString(name)}" +
                $"&email={Uri.EscapeDataString(email)}"
            );
        }

        [HttpPost]
        [Route("Cancel")]
        public async Task<IActionResult> Cancel()
        {
            var tourname = Request.Form["tourname"].ToString() ?? string.Empty;
            var name     = Request.Form["name"].ToString() ?? string.Empty;
            var email    = Request.Form["email"].ToString() ?? string.Empty;
            var cancelReason = Request.Form["reason"].ToString() ?? string.Empty;

            var message = $"{tourname};{name};{email};{cancelReason}";

            var headers = new Dictionary<string, object?>
            {
                { "subject", "tour" },
                { "action", "canceled" }
            };

            await SendMessage(message, headers);

            return Redirect(
                $"/BookingCanceled?tourname={Uri.EscapeDataString(tourname)}" +
                $"&name={Uri.EscapeDataString(name)}"
            );
        }

        private async Task SendMessage(string message, IDictionary<string, object?> headers)
        {
            var factory = new ConnectionFactory
            {
                Uri = new Uri("amqp://webapp:webapp@localhost:5672")
            };

            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            var body = Encoding.UTF8.GetBytes(message);

            var props = new BasicProperties
            {
                Headers = headers,
                UserId = "webapp"
            };

            await channel.BasicPublishAsync(
                exchange: "webappExchange",
                routingKey: "",
                mandatory: false,
                basicProperties: props,
                body: body
            );

            await channel.CloseAsync();
            await connection.CloseAsync();
        }
    }
}
