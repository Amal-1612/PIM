namespace T4G3_PIM.Domain;

public class Suppliers : IFilterable
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }

    public override string ToString()
    {
        return Name;
    }
    
    public string[] GetFilterFields() => new[]
    {
        ID.ToString(),
        Name,
        Phone
    };
}