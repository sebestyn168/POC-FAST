using System.Reflection;

namespace FAST.POC.Auto.Client;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Auto.Client.AssemblyMarker).Assembly;

}
