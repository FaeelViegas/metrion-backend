using ProdM.Database.Repository;
using ProdM.Domain.Entity.Device;

namespace ProdM.MessageProcessor.Services.Interfaces;

public interface IMessageParser
{
    int ManufacturerId { get; }
    Task<DeviceTelemetry?> ParseMessage(DeviceMessage message, DeviceTelemetryRepository telemetryRepository);
}