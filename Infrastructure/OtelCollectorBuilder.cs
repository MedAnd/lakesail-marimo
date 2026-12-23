internal static class OtelCollectorBuilder
{
    internal static IResourceBuilder<ContainerResource> AddOtelCollectorInfrastructure(IDistributedApplicationBuilder builder)
    {
        return builder.AddContainer("otel-collector", "otel/opentelemetry-collector-contrib", "0.167.0")
            .WithContainerRuntimeArgs("--add-host=host.docker.internal:host-gateway")
            .WithBindMount("config/otel-collector/otel-collector.yaml", "/etc/otelcol-contrib/config.yaml", isReadOnly: true)
            .WithHttpEndpoint(targetPort: 4318, name: "otlp");
    }
}
