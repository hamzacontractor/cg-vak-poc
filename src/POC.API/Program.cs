using POC.API;

WebApplication
    .CreateBuilder(args)
    .ConfigureServices()
    .Build()
    .ConfigurePipeline()
    .Run();