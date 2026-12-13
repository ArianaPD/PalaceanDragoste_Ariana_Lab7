using SQLite;

namespace PalaceanDragoste_Ariana_Lab7.Models;

public class ShopList
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [MaxLength(250), Unique]
    public string Description { get; set; } = string.Empty;

    public decimal Budget { get; set; }

    public DateTime Date { get; set; }
}