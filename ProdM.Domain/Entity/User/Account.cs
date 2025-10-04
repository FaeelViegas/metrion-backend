using System.ComponentModel.DataAnnotations;

namespace ProdM.Domain.Entity.User;

public class Account
{
    [Key]
    public int AccountId { get; set; }
    public string Name { get; set; }
}