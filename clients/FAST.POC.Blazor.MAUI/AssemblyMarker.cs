using System.Reflection;

namespace FAST.POC.Client.MAUI;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Client.MAUI.AssemblyMarker).Assembly;

}
