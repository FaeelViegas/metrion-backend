using System.ComponentModel.DataAnnotations;

namespace ProdM.Domain.Entity.Device;

public class DeviceMessage : BaseEntity
{
    [Key] 
    public int MessageId { get; set; }
    public int DeviceId { get; set; }
    public int Status { get; set; }
    public DateTime DateMessage { get; set; }
    public string RawMessage { get; set; }
    public string ParseMessage {get; set;}
}