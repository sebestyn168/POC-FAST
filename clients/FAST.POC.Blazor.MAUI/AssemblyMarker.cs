using System.Reflection;

namespace FAST.POC.Blazor.MAUI;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Blazor.MAUI.AssemblyMarker).Assembly;

}
