using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace Mango.Services.OrderAPI.RabbitMQSender
{
    public class RabbitMQOrderMessageSender : IRabbitMQOrderMessageSender
    {
        private readonly string _hostName;
        private readonly string _userName;
        private readonly string _password;
        private IConnection _connection;
        private const string Order_Created_RewardsUpdateQueue = "RewardsUpdateQueue";
        private const string Order_Created_EmailUpdateQueue = "EmailUpdateQueue";
        public RabbitMQOrderMessageSender()
        {   
            _hostName = "localhost";
            _password = "guest";
            _userName = "guest";
        }
        public void SendMessage(object Message, string excangeName)
        {
            if (ConnectionExists())
            {


                using var channel = _connection.CreateModel();
                channel.ExchangeDeclare(excangeName,ExchangeType.Direct,durable:false);
                channel.QueueDeclare(Order_Created_EmailUpdateQueue, false, false, false, null);
                channel.QueueDeclare(Order_Created_RewardsUpdateQueue, false, false, false, null);

                channel.QueueBind(Order_Created_EmailUpdateQueue,excangeName,"EmailUpdate");
                channel.QueueBind(Order_Created_RewardsUpdateQueue, excangeName, "RewardsUpdate");

                var json = JsonConvert.SerializeObject(Message);
                var body = Encoding.UTF8.GetBytes(json);
                channel.BasicPublish(exchange:excangeName, "EmailUpdate", null, body: body);
                channel.BasicPublish(exchange: excangeName, "RewardsUpdate", null, body: body);
            }

        }
        private void CreateConnection()
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _hostName,
                    UserName = _userName,
                    Password = _password
                };
                _connection = factory.CreateConnection();
            }
            catch (Exception ex )
            {

                throw;
            }
        }
        private bool ConnectionExists()
        {
            if (_connection != null)
            {
                return true;
            }
            CreateConnection();
            return true;
        }
    }
}
