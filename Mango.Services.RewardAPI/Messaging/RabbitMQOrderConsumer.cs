
using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Services;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading.Channels;

namespace Mango.Services.RewardAPI.Messaging
{
    public class RabbitMQOrderConsumer : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly RewardsService _rewardsService;
        private IConnection _connection;
        private IModel _channel;

        private const string Order_Created_RewardsUpdateQueue = "RewardsUpdateQueue";
        private  string ExcangeName = "";
        public RabbitMQOrderConsumer(IConfiguration configuration, RewardsService rewardsService)
        {
            _configuration = configuration;
            _rewardsService = rewardsService;
            ExcangeName = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic");
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare(ExcangeName, ExchangeType.Direct);
            _channel.QueueDeclare(Order_Created_RewardsUpdateQueue,false,false,false,null);
            _channel.QueueBind(Order_Created_RewardsUpdateQueue,ExcangeName, "RewardsUpdate");

        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (ch, ea) =>
            {
                var content = Encoding.UTF8.GetString(ea.Body.ToArray());
                RewardsMessage rewardsMessage = JsonConvert.DeserializeObject<RewardsMessage>(content);
                HandleMessage(rewardsMessage).GetAwaiter().GetResult();
                _channel.BasicAck(ea.DeliveryTag,false);
            };

            _channel.BasicConsume(Order_Created_RewardsUpdateQueue, false,consumer);
            return Task.CompletedTask;
        }
        private async Task HandleMessage(RewardsMessage rewardsMessage)
        {
            _rewardsService.UpdateRewards(rewardsMessage).GetAwaiter().GetResult();
        }
    }
}
