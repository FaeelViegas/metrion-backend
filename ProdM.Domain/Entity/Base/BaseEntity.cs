namespace ProdM.Domain.Entity;

public class BaseEntity
{
    public int UserId { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime ChangeDate { get; set; }
}