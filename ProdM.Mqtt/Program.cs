using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProdM.Database.Repository;
using ProdM.MessageProcessor.Services.Implementations;
using ProdM.MessageProcessor.Services.Implementations.Parsers;
using ProdM.MessageProcessor.Services.Interfaces;
using ProdM.Mqtt.Services;
using ProdM.Mqtt.Utils;

namespace ProdM.Mqtt;

public abstract class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Iniciando PRODM.Mqtt...");

        var services = ConfigureServices();
        var serviceProvider = services.BuildServiceProvider();

        var mqttService = serviceProvider.GetRequiredService<MqttService>();

        if (!mqttService.IsConnected)
        {
            Console.WriteLine("Tentando reconectar...");
            mqttService.ConnectAsync().GetAwaiter().GetResult();
        }

        Console.WriteLine("Serviço MQTT iniciado. Pressione Enter para sair.");
        Console.ReadLine();
    }

    private static IServiceCollection ConfigureServices()
    {
        try
        {
            Console.WriteLine("Configurando serviços...");

            string configFile = "mqttsettings.json";
            if (!File.Exists(configFile))
            {
                Console.WriteLine($"AVISO: Arquivo {configFile} não encontrado em {Directory.GetCurrentDirectory()}");
            }

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(configFile, optional: false)
                .Build();

            try
            {
                Database.Configuration.Initialize(configuration);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AVISO: Erro ao inicializar configuração do banco de dados: {ex.Message}");
            }

            var services = new ServiceCollection();

            services.AddSingleton(configuration);
            
            // Registrar repositórios
            services.AddSingleton<DeviceMessageRepository>();
            services.AddSingleton<DeviceRepository>();
            services.AddSingleton<ProtocolRepository>();
            services.AddSingleton<DeviceTelemetryRepository>();
            
            // Registrar parser e serviços
            services.AddSingleton<DefaultParser>();
            services.AddSingleton<IMessageParserService, MessageParserService>();
            
            services.AddSingleton<MqttService>(provider =>
            {
                var mqttConfig = configuration.GetSection("Mqtt").Get<MqttConfiguration>();
                if (mqttConfig == null)
                {
                    throw new InvalidOperationException("Configuração MQTT não encontrada em mqttsettings.json");
                }

                Console.WriteLine($"Criando serviço MQTT com broker: {mqttConfig.BrokerHost}:{mqttConfig.BrokerPort}");
                return new MqttService
                (
                    mqttConfig,
                    provider.GetRequiredService<DeviceMessageRepository>(),
                    provider.GetRequiredService<DeviceRepository>(),
                    provider.GetRequiredService<ProtocolRepository>(),
                    provider.GetRequiredService<IMessageParserService>()
                );
            });

            Console.WriteLine("Serviços configurados com sucesso.");
            return services;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO na configuração de serviços: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            throw;
        }
    }
}