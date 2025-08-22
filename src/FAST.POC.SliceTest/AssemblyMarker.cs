using System.Reflection;

namespace FAST.POC.SliceTest;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.SliceTest.AssemblyMarker).Assembly;

}
