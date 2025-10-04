using System.ComponentModel.DataAnnotations;

namespace ProdM.Domain.Entity.User;

public class Users
{
    [Key]
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Mail { get; set; }
    public string? Pwd { get; set; }
    public int AccountId { get; set; }
    public int Master { get; set; }
    public int Active { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime ChangeDate { get; set; }
}