namespace FAST.POC.Models;

public class Counter
{
    public Guid Id { get; set; }

    public long Value { get; set; }

    public DateTime? DateTime { get; set; }

    public string Client { get; set; } = string.Empty;
}
