using System.ComponentModel.DataAnnotations;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }
}
