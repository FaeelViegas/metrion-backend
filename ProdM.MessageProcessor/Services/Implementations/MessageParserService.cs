using ProdM.Database.Repository;
using ProdM.Domain.Entity.Device;
using ProdM.MessageProcessor.Services.Implementations.Parsers;
using ProdM.MessageProcessor.Services.Interfaces;

namespace ProdM.MessageProcessor.Services.Implementations;

public class MessageParserService : IMessageParserService
{
    private readonly DefaultParser _defaultParser;
    private readonly DeviceTelemetryRepository _telemetryRepository;

    public MessageParserService(
        DeviceTelemetryRepository telemetryRepository,
        DefaultParser defaultParser)
    {
        _telemetryRepository = telemetryRepository;
        _defaultParser = defaultParser;
    }

    public async Task<DeviceTelemetry?> ProcessUnparsedMessages(DeviceMessage message)
    {
        var telemetry = await _defaultParser.ParseMessage(message, _telemetryRepository);
        
        if (telemetry != null)
        {
            await _telemetryRepository.UpdateMessageStatus(message.MessageId, 1);
        }

        return telemetry;
    }
}