using System.Reflection;

namespace FAST.POC.Blazor.Server;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Blazor.Server.AssemblyMarker).Assembly;

}
