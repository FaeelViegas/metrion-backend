using System.ComponentModel.DataAnnotations;

namespace ProdM.Domain.Entity.Device
{
    public class Protocol : BaseEntity
    {
        [Key] public int ProtocolId { get; set; }
        public string Name { get; set; }
        public string ParseScript { get; set; }
    }
}