using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptSerializerServiceTests
{
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private static readonly Profile Sample = new("John Doe", 30, new Address("Anytown", "CA"));

    private readonly JavaScriptSerializerService _serializer = new();

    [Fact]
    public void SerializeValueMatchesTheStaticSerializer()
    {
        Assert.Equal(JavaScriptSerializer.Serialize(Sample, serializerOptions: WebOptions), _serializer.Serialize(Sample, serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeDeclaredTypeMatchesTheStaticSerializer()
    {
        Assert.Equal(
            JavaScriptSerializer.Serialize(Sample, typeof(Profile), serializerOptions: WebOptions),
            _serializer.Serialize(Sample, typeof(Profile), serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeVariableNameMatchesTheStaticSerializer()
    {
        Assert.Equal(
            JavaScriptSerializer.Serialize(Sample, "hero", serializerOptions: WebOptions),
            _serializer.Serialize(Sample, "hero", serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeJsonMatchesTheStaticSerializer()
    {
        // lang=json
        const string json = """{"a":1}""";

        Assert.Equal(JavaScriptSerializer.Serialize(json), _serializer.Serialize(json));
    }

    [Fact]
    public void SerializeJsonWithVariableNameMatchesTheStaticSerializer()
    {
        // lang=json
        const string json = """{"a":1}""";

        Assert.Equal(JavaScriptSerializer.Serialize(json, "data"), _serializer.Serialize(json, "data"));
    }

    [Fact]
    public void SerializeToUtf8BytesMatchesTheStaticSerializer()
    {
        Assert.Equal(
            JavaScriptSerializer.SerializeToUtf8Bytes(Sample, serializerOptions: WebOptions),
            _serializer.SerializeToUtf8Bytes(Sample, serializerOptions: WebOptions));
    }

    [Fact]
    public async Task SerializeToStreamAsyncWritesTheStaticSerializerOutputAsync()
    {
        await using MemoryStream output = new();

        await _serializer.SerializeToStreamAsync(output, Sample, serializerOptions: WebOptions, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(JavaScriptSerializer.Serialize(Sample, serializerOptions: WebOptions), Encoding.UTF8.GetString(output.ToArray()));
    }

    [Fact]
    public void AddJavaScriptSerializerRegistersTheServiceAsASingleton()
    {
        ServiceCollection services = new();

        services.AddJavaScriptSerializer();

        ServiceDescriptor descriptor = Assert.Single(services);
        Assert.Equal(typeof(IJavaScriptSerializer), descriptor.ServiceType);
        Assert.Equal(typeof(JavaScriptSerializerService), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
    }

    [Fact]
    public void AddJavaScriptSerializerCalledTwiceRegistersOnce()
    {
        ServiceCollection services = new();

        services.AddJavaScriptSerializer().AddJavaScriptSerializer();

        Assert.Single(services);
    }

    [Fact]
    public void AddJavaScriptSerializerKeepsAnExistingRegistration()
    {
        ServiceCollection services = new();
        services.AddSingleton<IJavaScriptSerializer, CustomSerializer>();

        services.AddJavaScriptSerializer();

        ServiceDescriptor descriptor = Assert.Single(services);
        Assert.Equal(typeof(CustomSerializer), descriptor.ImplementationType);
    }

    [Fact]
    public void AddJavaScriptSerializerRejectsNullServices()
    {
        IServiceCollection? missing = null;

        Assert.Throws<ArgumentNullException>(() => missing!.AddJavaScriptSerializer());
    }

    private sealed class CustomSerializer : IJavaScriptSerializer
    {
        public string Serialize(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public string Serialize(object? value, Type? declaredType, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public string Serialize(object? value, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public string Serialize(string json, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public string Serialize(string json, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public byte[] SerializeToUtf8Bytes(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }

        public Task SerializeToStreamAsync(
            Stream output,
            object? value,
            JavaScriptOutputFormatterOptions? options = null,
            JsonSerializerOptions? serializerOptions = null,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
