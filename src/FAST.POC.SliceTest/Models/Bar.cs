namespace FAST.POC.SliceTest.Models;

public class Bar : FooBar
{
    public string Name { get; set; } = "";

    public int Temperature { get; set; }

    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
}
