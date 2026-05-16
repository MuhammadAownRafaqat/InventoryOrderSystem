namespace InventoryOrderSystem.Core.Models;
public class Invoice {
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public decimal TotalAmount { get; set; }
    public System.DateTime InvoiceDate { get; set; }
}
