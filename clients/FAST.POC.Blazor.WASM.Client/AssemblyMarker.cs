using System.Reflection;

namespace FAST.POC.Blazor.WASM.Client;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.Blazor.WASM.Client.AssemblyMarker).Assembly;
}
