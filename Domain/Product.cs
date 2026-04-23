using System.ComponentModel;

namespace T4G3_PIM.Domain;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Category Category { get; set; }
}