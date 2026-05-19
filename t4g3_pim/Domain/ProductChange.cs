using System;

namespace T4G3_PIM.Domain;

public class ProductChange
{
    public int ID { get; set; }
    public int ProductID { get; set; }
    public string Change { get; set; } = "";
    public string OldValue { get; set; } = "";
    public string NewValue { get; set; } = "";
    public DateTime ChangedAt { get; set; }
}