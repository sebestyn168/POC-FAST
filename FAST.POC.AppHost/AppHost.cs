using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<FAST_POC_Client_MAUI>("aa-fast-poc-client-maui")
    .WithExplicitStart()
    ;

builder.AddProject<FAST_POC_Auto>("ab-fast-poc-auto")
    //.WithExplicitStart()
    ;

builder.AddProject<FAST_POC_Client_Server>("ac-fast-poc-client-server")
    //.WithExplicitStart()
    ;

builder.AddProject<FAST_POC_Client_WASM>("ad-fast-poc-client-wasm")
    //.WithExplicitStart()
    ;

builder.Build().Run();
