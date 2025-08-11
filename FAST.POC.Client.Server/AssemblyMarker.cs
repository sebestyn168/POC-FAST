using System.Reflection;

namespace FAST.POC.Client.Server;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Client.Server.AssemblyMarker).Assembly;

}
