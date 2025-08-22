using System.Reflection;

namespace FAST.POC.Blazor.WASM.Standalone;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Blazor.WASM.Standalone.AssemblyMarker).Assembly;

}
