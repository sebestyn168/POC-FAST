using System.Reflection;

namespace FAST.POC.Blazor.Auto.Client;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Blazor.Auto.Client.AssemblyMarker).Assembly;

}
