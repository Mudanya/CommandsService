using System.Text;
using CommandsService.EventProcessor;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CommandsService.AsynDataServices;

public class MessageBusSubscriber : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IEventProcessor _eventProcessor;
    private IConnection _connection;
    private IChannel _channel;
    private string _queueName;

    public MessageBusSubscriber(IConfiguration configuration, IEventProcessor eventProcessor)
    {
        _configuration = configuration;
        _eventProcessor = eventProcessor;


    }

    private async Task InitializeRabbitMQ()
    {
        var factory = new ConnectionFactory() { HostName = _configuration["RabbitMQHost"], Port = int.Parse(_configuration["RabbitMQPort"]) };

        try
        {
            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
            await _channel.ExchangeDeclareAsync(exchange: "trigger", type: ExchangeType.Fanout);
            _queueName = (await _channel.QueueDeclareAsync()).QueueName;
            await _channel.QueueBindAsync(queue: _queueName, exchange: "trigger", routingKey: string.Empty);
            Console.WriteLine("--> Connected to Message Bus");
            _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdown;

        }
        catch (Exception ex)
        {
            Console.WriteLine($"--> Could not connect to the Message Bus: {ex.Message}");
        }
    }

    private async Task RabbitMQ_ConnectionShutdown(object sender, ShutdownEventArgs @event)
    {
        Console.WriteLine("--> Connection Shutdown");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();
        await InitializeRabbitMQ();
        if (_channel == null)
        {
            Console.WriteLine("--> Could not start consuming, RabbitMQ channel is null.");
            return;
        }
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (ModuleHandle, ea) =>
       {
           Console.WriteLine("--> Event Received!");

           var body = ea.Body.ToArray();
           var message = Encoding.UTF8.GetString(body);

           _eventProcessor.ProcessEvent(message);
       };

        await _channel.BasicConsumeAsync(queue: _queueName, autoAck: true, consumer: consumer);

    
    }

    public  override void Dispose()
    {
        if (_channel?.IsOpen == true)
        {
             _channel.CloseAsync().GetAwaiter().GetResult();
             _connection.CloseAsync().GetAwaiter().GetResult();
        }
        base.Dispose();
    }
}