using System.Text;
using MQTTnet;
using MQTTnet.Client;
using ProdM.Database.Repository;
using ProdM.MessageProcessor.Services.Interfaces;
using ProdM.Mqtt.Utils;

namespace ProdM.Mqtt.Services
{
    public class MqttService
    {
        private readonly IMqttClient _mqttClient;
        private readonly MqttConfiguration _mqttConfig;
        private readonly DeviceMessageRepository _deviceMessageRepo;
        private readonly DeviceRepository _deviceRepo;
        private readonly ProtocolRepository _protocolRepo;
        private readonly IMessageParserService _messageParserService;

        public bool IsConnected => _mqttClient?.IsConnected ?? false;

        public MqttService
        (
            MqttConfiguration mqttConfig,
            DeviceMessageRepository deviceMessageRepo,
            DeviceRepository deviceRepo,
            ProtocolRepository protocolRepo,
            IMessageParserService messageParserService
        )
        {
            _mqttConfig = mqttConfig;
            _deviceMessageRepo = deviceMessageRepo;
            _deviceRepo = deviceRepo;
            _protocolRepo = protocolRepo;
            _messageParserService = messageParserService;

            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();

            _mqttClient.ApplicationMessageReceivedAsync += OnMqttMessageReceived;

            _mqttClient.DisconnectedAsync += async e =>
            {
                Console.WriteLine(
                    $"[{DateTime.Now}] Desconectado do broker MQTT. Tentando reconectar em 5 segundos...");
                await Task.Delay(TimeSpan.FromSeconds(5));
                await ConnectAsync();
            };

            ConnectAsync().GetAwaiter().GetResult();
        }

        public async Task ConnectAsync()
        {
            try
            {
                Console.WriteLine(
                    $"[{DateTime.Now}] Conectando ao broker MQTT: {_mqttConfig.BrokerHost}:{_mqttConfig.BrokerPort}");

                var optionsBuilder = new MqttClientOptionsBuilder()
                    .WithClientId(_mqttConfig.ClientId)
                    .WithTcpServer(_mqttConfig.BrokerHost, _mqttConfig.BrokerPort)
                    .WithCredentials(_mqttConfig.Username, _mqttConfig.Password)
                    .WithCleanSession()
                    .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                    .WithTimeout(TimeSpan.FromSeconds(30));

                if (_mqttConfig.BrokerPort == 8883)
                {
                    optionsBuilder.WithTls();
                }

                var options = optionsBuilder.Build();

                await _mqttClient.ConnectAsync(options);

                var topicFilter = new MqttTopicFilterBuilder()
                    .WithTopic("/Metrion/data")
                    .Build();

                await _mqttClient.SubscribeAsync(topicFilter);

                Console.WriteLine(
                    $"[{DateTime.Now}] Conectado ao broker MQTT com sucesso. Inscrito no tópico: /Metrion/data");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] Erro ao conectar ao broker MQTT: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now}] Stack trace: {ex.StackTrace}");

                await Task.Delay(TimeSpan.FromSeconds(10));
                await ConnectAsync();
            }
        }

        private async Task OnMqttMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            try
            {
                string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                await ProcessMessage(payload);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] Erro ao processar mensagem MQTT: {ex.Message}");
            }
        }

        private async Task ProcessMessage(string messageJson)
        {
            try
            {
                var savedMessage = await _deviceMessageRepo.PostMqtt(messageJson);

                if (savedMessage != null)
                {
                    var devices = await _deviceRepo.GetDeviceById(savedMessage.DeviceId);
                    var device = devices?.FirstOrDefault();

                    if (device != null)
                    {
                        var protocol = await _protocolRepo.GetById(0, device.ProtocolId);
                        if (protocol != null && !string.IsNullOrEmpty(protocol.ParseScript))
                        {
                            // Console.WriteLine($"[{DateTime.Now}] Executando protocolo: {protocol.Name}");
                            var executor = new MessageProcessor.Services.Executors.JavaScriptExecutor();
                            var parsedResult = executor.ExecuteScript(protocol.ParseScript, savedMessage.RawMessage);
                            savedMessage.ParseMessage = parsedResult;
                            await _deviceMessageRepo.Put(1, 2, savedMessage);
                        }
                        else
                            Console.WriteLine($"[{DateTime.Now}] Protocolo não encontrado ou vazio para o dispositivo");

                        await _messageParserService.ProcessUnparsedMessages(savedMessage);
                    }
                    else
                    {
                        Console.WriteLine(
                            $"[{DateTime.Now}] Dispositivo não encontrado para DeviceId={savedMessage.DeviceId}");
                    }
                }
                else
                {
                    Console.WriteLine($"[{DateTime.Now}] Falha ao salvar mensagem no banco de dados");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] Erro ao processar mensagem MQTT: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now}] Stack trace: {ex.StackTrace}");
            }
        }
    }
}