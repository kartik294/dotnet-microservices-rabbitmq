namespace OrderService.Models;

public class Order
{
    public int OrderId {get; set;}
    public int UserId { get; set;}
    public string Status {get;set;} = string.Empty;
    
}