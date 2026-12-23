internal static class LakeSailBuilder
{
    internal static IResourceBuilder<ContainerResource> AddLakeSailInfrastructure(IDistributedApplicationBuilder builder, IResourceBuilder<ContainerResource> otelCollector) 
    {
        return builder.AddDockerfile("sail", "./docker/sail", "Dockerfile")
            .WithContainerRuntimeArgs("--add-host=host.docker.internal:host-gateway")
            .WithImageTag("sail-aspire")
            .WithBuildArg("PYSAIL_VERSION", "0.8.0")
            .WithBuildArg("PYSPARK_VERSION", "4.3.0")
            .WithArgs("spark", "server", "--ip", "0.0.0.0", "--port", "50051")
            .WithBindMount("./data", "/data")
            .WithEndpoint(name: "spark-connect", scheme: "tcp", targetPort: 50051, isExternal: true)
            .WithEnvironment(context =>
            {
                context.EnvironmentVariables["SAIL_TELEMETRY__EXPORTER__OTLP__ENDPOINT"] = "http://host.docker.internal:19217";
                context.EnvironmentVariables["SAIL_TELEMETRY__EXPORTER__OTLP__PROTOCOL"] = "grpc";
                context.EnvironmentVariables["SAIL_TELEMETRY__EXPORTER__OTLP__SIGNALS"] = "[\"traces\", \"metrics\", \"logs\"]";
                context.EnvironmentVariables["SAIL_TELEMETRY__EXPORTER__SYSTEM__SIGNALS"] = "[\"metrics\"]";
                context.EnvironmentVariables["SOUNDING_CONTAINER_ID"] = "sail";
            })
            .WithSounding(otelCollector.GetEndpoint("otlp"));
    }
}