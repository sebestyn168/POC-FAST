using System.Reflection;

namespace FAST.POC.WASM.Client;

public static class AssemblyMarker
{
    public static Assembly Assembly { get; private set; } = typeof(FAST.POC.WASM.Client.AssemblyMarker).Assembly;
}
