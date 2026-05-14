namespace T4G3_PIM.Domain;

public class Category : IFilterable
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public string[] GetFilterFields() => new[]
    {
        ID.ToString(),
        Name,
        Description
    };
//funktion fortæller at navnene i dropdown skal vises
    public override string ToString()
    {
        return Name;
    }
}