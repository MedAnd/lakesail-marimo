var builder = DistributedApplication.CreateBuilder(args);

var otelCollector = OtelCollectorBuilder.AddOtelCollectorInfrastructure(builder);

var lakeSail = LakeSailBuilder.AddLakeSailInfrastructure(builder, otelCollector);

MarimoBuilder.AddMarimoInfrastructure(builder, lakeSail, otelCollector);

builder.Build().Run();