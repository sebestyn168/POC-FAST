namespace FAST.POC.SliceTest.Models;

public class Foo2 : FooBase
{
    public string Name { get; set; } = "";

    public int Temperature { get; set; }

    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
}
