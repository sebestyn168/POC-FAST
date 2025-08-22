using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<FAST_POC_Blazor_MAUI>("aa-fblazor-maui")
    .WithExplicitStart()
    ;

builder.AddProject<FAST_POC_Blazor_Auto>("ab-blazor-auto");

builder.AddProject<FAST_POC_Blazor_Server>("ac-blazor-server");

builder.AddProject<FAST_POC_Blazor_WASM_Standalone>("ad-blazor-wasm-standalone");

builder.AddProject<FAST_POC_Blazor_WASM_Host>("ae-blazor-wasm-host");

builder.Build().Run();
