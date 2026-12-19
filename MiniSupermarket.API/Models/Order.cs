using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

[Table("Orders")]
public sealed class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required, StringLength(50)]
    public string CashierUsername { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public Customer? Customer { get; set; }
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
}
