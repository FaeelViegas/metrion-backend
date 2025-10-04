using System.Text.Json;
using ProdM.Database.Repository;
using ProdM.Domain.Entity.Device;

namespace ProdM.MessageProcessor.Services.Implementations.Parsers;

public class DefaultParser
{
    public DefaultParser()
    {
    }

    public async Task<DeviceTelemetry?> ParseMessage(DeviceMessage message,
        DeviceTelemetryRepository telemetryRepository)
    {
        try
        {
            // Verifica se o dado foi processado
            if (message.ParseMessage == message.RawMessage)
            {
                Console.WriteLine($"[{DateTime.Now}] Mensagem {message.MessageId} não foi processada por nenhum protocolo");
                return null;
            }
            
            var jsonData = JsonDocument.Parse(message.ParseMessage);
            var root = jsonData.RootElement;

            var telemetry = new DeviceTelemetry
            {
                DeviceId = message.DeviceId,
                MessageId = Convert.ToInt32(message.MessageId),
                TimestampMessage = message.DateMessage,

                // Battery fields
                BatteryCurrent = GetDecimalValue(root, "battery_current"),
                BatteryVoltage = GetDecimalValue(root, "battery_voltage"),
                BatteryLevel = GetIntValue(root, "batt_level"),
                ChargingStatus = GetIntValue(root, "charging_status"),
                
                // Engine/vehicle status
                EngineIgnition = GetIntValue(root, "engine_ignition"),
                ExternalVoltage = GetDecimalValue(root, "external_voltage"),
                MovementStatus = GetIntValue(root, "movement_status"),

                // Position fields
                Altitude = GetDecimalValue(root, "altitude"),
                Direction = GetDecimalValue(root, "direction"),
                Latitude = GetDecimalValue(root, "latitude"),
                Longitude = GetDecimalValue(root, "longitude"),
                Speed = GetDecimalValue(root, "speed"),

                // Device fields
                PayloadType = GetStringValue(root, "payload_type"),
                Temperature = GetDecimalValue(root, "temperature"),
                DeviceMode = GetStringValue(root, "device_mode"),
                MacData = GetMacData(root),

                // Counter fields
                TotalIn = GetIntValue(root, "total_in"),
                TotalOut = GetIntValue(root, "total_out"),
                PeriodIn = GetIntValue(root, "period_in"),
                PeriodOut = GetIntValue(root, "period_out"),
                Distance = GetDecimalValue(root, "ranging_distance"),
                Vibration = GetDecimalValue(root, "vibration"),
                EngineRpm =  GetDecimalValue(root, "engine_rpm"),
                EngineTemperature = GetDecimalValue(root, "engine_temperature"),
                FuelLevel = GetDecimalValue(root, "fuel_level"),
                FuelConsumption = GetDecimalValue(root, "fuel_consumption"),
                Odometer = GetDecimalValue(root, "odometer"),
                EngineHours = GetDecimalValue(root, "engine_hours"),
                Humidity = GetDecimalValue(root, "humidity"),
                AmbientLight = GetDecimalValue(root, "ambient_light"),
                NoiseLevel = GetDecimalValue(root, "noise_level"),
                DoorStatus = GetIntValue(root, "door_status"),
                DigitalInputs = GetIntValue(root, "digital_inputs"),
                DigitalOutputs = GetIntValue(root, "digital_outputs"),
            };

            await telemetryRepository.Post(1, 2, telemetry);
            return telemetry;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing message: {ex.Message}");
            throw;
        }
    }

    private decimal? GetDecimalValue(JsonElement root, string propertyPath)
    {
        if (TryGetJsonValue(root, propertyPath, out JsonElement value))
        {
            try
            {
                switch (value.ValueKind)
                {
                    case JsonValueKind.Number:
                        return value.GetDecimal();
                    case JsonValueKind.String:
                        string stringValue = value.GetString().TrimEnd('°', 'C', ' ');
                        if (decimal.TryParse(stringValue,
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out decimal result))
                        {
                            return result;
                        }

                        break;
                    case JsonValueKind.True:
                        return 1;
                    case JsonValueKind.False:
                        return 0;
                    case JsonValueKind.Null:
                        return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting value {propertyPath}: {ex.Message}");
            }
        }

        return null;
    }

    private int? GetIntValue(JsonElement root, string propertyPath)
    {
        if (TryGetJsonValue(root, propertyPath, out JsonElement value))
        {
            try
            {
                switch (value.ValueKind)
                {
                    case JsonValueKind.Number:
                        return value.GetInt32();
                    case JsonValueKind.String:
                        string stringValue = value.GetString().ToLower();

                        if (int.TryParse(stringValue, out int intResult))
                        {
                            return intResult;
                        }

                        if (decimal.TryParse(stringValue,
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out decimal decimalResult))
                        {
                            return (int)decimalResult;
                        }

                        if (stringValue == "true" || stringValue == "on" || stringValue == "yes")
                            return 1;
                        if (stringValue == "false" || stringValue == "off" || stringValue == "no")
                            return 0;
                        break;
                    case JsonValueKind.True:
                        return 1;
                    case JsonValueKind.False:
                        return 0;
                    case JsonValueKind.Null:
                        return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting value {propertyPath}: {ex.Message}");
            }
        }

        return null;
    }

    private string GetStringValue(JsonElement root, string propertyPath)
    {
        if (TryGetJsonValue(root, propertyPath, out JsonElement value))
        {
            try
            {
                switch (value.ValueKind)
                {
                    case JsonValueKind.String:
                        return value.GetString();
                    case JsonValueKind.Number:
                        return value.GetRawText();
                    case JsonValueKind.True:
                        return "true";
                    case JsonValueKind.False:
                        return "false";
                    case JsonValueKind.Null:
                        return null!;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting value {propertyPath}: {ex.Message}");
            }
        }

        return null!;
    }

    private string GetMacData(JsonElement root)
    {
        if (TryGetJsonValue(root, "mac_data", out JsonElement macDataArray))
        {
            try
            {
                switch (macDataArray.ValueKind)
                {
                    case JsonValueKind.Array:
                        return macDataArray.GetRawText();
                    case JsonValueKind.String:
                        return macDataArray.GetString();
                    default:
                        return macDataArray.GetRawText();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting mac_data: {ex.Message}");
            }
        }

        if (TryGetJsonValue(root, "pos_data", out JsonElement posDataArray))
        {
            try
            {
                switch (posDataArray.ValueKind)
                {
                    case JsonValueKind.Array:
                        return posDataArray.GetRawText();
                    case JsonValueKind.String:
                        return posDataArray.GetString();
                    default:
                        return posDataArray.GetRawText();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting pos_data: {ex.Message}");
            }
        }

        return null!;
    }

    private bool TryGetJsonValue(JsonElement root, string propertyPath, out JsonElement value)
    {
        value = root;
        try
        {
            if (root.TryGetProperty(propertyPath, out JsonElement result))
            {
                value = result;
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accessing property {propertyPath}: {ex.Message}");
        }

        return false;
    }
}