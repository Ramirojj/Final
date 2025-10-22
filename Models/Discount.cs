using System;
using System.ComponentModel.DataAnnotations.Schema;

public class Discount
{
    public int DiscountId { get; set; }
    public int Code { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int ProductId { get; set; }
    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
}
