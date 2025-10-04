using ProdM.Domain.Entity.Device;

namespace ProdM.MessageProcessor.Services.Interfaces;

public interface IMessageParserService
{
    Task<DeviceTelemetry?> ProcessUnparsedMessages(DeviceMessage message);
}