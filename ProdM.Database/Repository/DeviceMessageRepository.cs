using Newtonsoft.Json;
using ProdM.Database.Repository.Base;
using ProdM.Domain.Entity.Device;

namespace ProdM.Database.Repository;

public sealed class DeviceMessageRepository : BaseRepository<DeviceMessage>
{
    public async Task<DeviceMessage?> PostMqtt(string menssageJson)
    {
        DeviceRepository devRep = new();
        try
        {
            var mqttData = JsonConvert.DeserializeObject<dynamic>(menssageJson);
            foreach (var data in mqttData.data)
            {
                string deviceMac = data.mac.ToString();
                Device device = await devRep.GetByIdent(deviceMac);
    
                if (device.DeviceId > 0)
                {
                    double timestamp = Convert.ToDouble(data.timestamp);
        
                    DateTime messageTime = timestamp > 10000000000
                        ? DateTimeOffset.FromUnixTimeMilliseconds((long)timestamp).UtcDateTime
                        : DateTimeOffset.FromUnixTimeSeconds((long)timestamp).UtcDateTime;

                    // Aplicar o timezone do Brasil (UTC-3)
                    TimeZoneInfo brasilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                    messageTime = TimeZoneInfo.ConvertTimeFromUtc(messageTime, brasilTimeZone);
                    messageTime = messageTime.AddHours(-3); //Tive um pequeno problema na imterpretação do timezone, to forçando 3 horas a menos de forma provisoria
                    
                    string rawMessage = data.ToString();
                    DeviceMessage msg = new()
                    {
                        Status = 0,
                        DeviceId = device.DeviceId,
                        DateMessage = messageTime,
                        RawMessage = rawMessage,
                        ParseMessage = rawMessage
                    };
                    //Console.WriteLine(msg.DateMessage);
                    return await Post(1, 2, msg);
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception("Falha ao processar mensagem MQTT: " + ex.Message);
        }
    }
}