using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdM.Domain.Entity.Device;

public class Device : BaseEntity
{
    [Key] public int DeviceId { get; set; }
    public int AccountId { get; set; }
    public string Ident { get; set; }
    public int ProtocolId { get; set; }
    public string Name { get; set; }
    public int IsActive { get; set; }
    [NotMapped] public virtual Protocol? Protocol { get; set; }
}