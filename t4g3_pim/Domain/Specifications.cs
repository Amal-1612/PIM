namespace T4G3_PIM.Domain;

public class Specifications : IFilterable
{
    public int ID { get; set; }
    public int ProductID { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    
    public string[] GetFilterFields() =>  new[]
    {
        ID.ToString(),
        ProductID.ToString(),
        Key,
        Value
    };
}