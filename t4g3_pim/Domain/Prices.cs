namespace T4G3_PIM.Domain;

public class Prices : IFilterable
{
    public int ID { get; set; }
    public int ProductID { get; set; }
    public decimal Value { get; set; }

    public string[] GetFilterFields() => new[]
    {
        ID.ToString(),
        ProductID.ToString(),
        Value.ToString()
    };
}