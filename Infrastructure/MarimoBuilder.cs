internal static class MarimoBuilder
{
    internal static IResourceBuilder<ContainerResource> AddMarimoInfrastructure(IDistributedApplicationBuilder builder, 
        IResourceBuilder<ContainerResource> lakeSail, 
        IResourceBuilder<ContainerResource> otelCollector)
    {
        return builder.AddDockerfile("marimo", "./docker/marimo", "Dockerfile")
            .WithImageTag("marimo-aspire")
            .WithBuildArg("PYSAIL_VERSION", "0.8.0")
            .WithBuildArg("PYSPARK_VERSION", "4.3.0")
            .WithHttpEndpoint(name: "ui", targetPort: 8080, port: 8080)
            .WithEnvironment(context =>
            {
                context.EnvironmentVariables["SAIL_SPARK_CONNECT_URL"] = "sc://sail:50051";
                context.EnvironmentVariables["SOUNDING_CONTAINER_ID"] = "marimo";
            })
            .WithBindMount("./data", "/data")
            .WithBindMount("./sail-examples", "/sail-examples")
            .WithSounding(otelCollector.GetEndpoint("otlp"))
            .WaitFor(lakeSail);
    }
}