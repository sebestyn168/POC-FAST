using System.Reflection;

namespace FAST.POC.Views;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Views.AssemblyMarker).Assembly;
    public static Type MainLayout { get; private set; } = typeof(FAST.POC.Views.Components.Layout.MainLayout);
}
