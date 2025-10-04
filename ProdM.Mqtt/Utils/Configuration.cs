namespace ProdM.Mqtt.Utils;

public class MqttConfiguration
{
    public string BrokerHost { get; set; } = string.Empty;
    public int BrokerPort { get; set; } = 1883;
    public string ClientId { get; set; } = "PRODM_MqttClient";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}