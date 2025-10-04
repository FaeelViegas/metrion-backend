using System.ComponentModel.DataAnnotations;

namespace ProdM.Domain.Entity.Device;

    public class DeviceTelemetry : BaseEntity
    {
        [Key]
        public int TelemetryId { get; set; }
        public int DeviceId { get; set; }
        public int MessageId { get; set; }
        public DateTime TimestampMessage { get; set; }
        public decimal? BatteryCurrent { get; set; }
        public decimal? BatteryVoltage { get; set; }
        public int? EngineIgnition { get; set; }
        public decimal? ExternalVoltage { get; set; }
        public int? MovementStatus { get; set; }
        public decimal? Altitude { get; set; }
        public decimal? Direction { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Speed { get; set; }
        public int? ChargingStatus { get; set; }
        public int? BatteryLevel { get; set; }
        public string? PayloadType { get; set; }
        public decimal? Temperature { get; set; }
        public string? DeviceMode { get; set; }
        public string? MacData { get; set; }
        public int? TotalIn { get; set; }
        public int? TotalOut { get; set; }
        public int? PeriodIn { get; set; }
        public int? PeriodOut { get; set; }
        public decimal? Distance { get; set; }
        public decimal? Vibration { get; set; }
        public decimal? EngineRpm { get; set; }
        public decimal? EngineTemperature { get; set; }
        public decimal? FuelLevel { get; set; }
        public decimal? FuelConsumption { get; set; }
        public decimal? Odometer { get; set; }
        public decimal? EngineHours { get; set; }
        public decimal? Humidity { get; set; }
        public decimal? AmbientLight { get; set; }
        public decimal? NoiseLevel { get; set; }
        public int? DoorStatus { get; set; }
        public int? DigitalInputs { get; set; }
        public int? DigitalOutputs { get; set; }
    }