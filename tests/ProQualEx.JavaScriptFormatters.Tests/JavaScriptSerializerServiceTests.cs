using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptSerializerServiceTests
{
    private static readonly JavaScriptOutputFormatterOptions HeroOptions = new() { BindingName = "hero" };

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
            JavaScriptSerializer.Serialize(Sample, serializerOptions: WebOptions, declaredType: typeof(Profile)),
            _serializer.Serialize(Sample, serializerOptions: WebOptions, declaredType: typeof(Profile)));
    }

    [Fact]
    public void SerializeBindingNameMatchesTheStaticSerializer()
    {
        Assert.Equal(
            JavaScriptSerializer.Serialize(Sample, formatterOptions: HeroOptions, serializerOptions: WebOptions),
            _serializer.Serialize(Sample, formatterOptions: HeroOptions, serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeJsonMatchesTheStaticSerializer()
    {
        // lang=json
        const string json = """{"a":1}""";

        Assert.Equal(JavaScriptSerializer.Serialize(json), _serializer.Serialize(json));
    }

    [Fact]
    public void SerializeJsonWithBindingNameMatchesTheStaticSerializer()
    {
        // lang=json
        const string json = """{"a":1}""";

        Assert.Equal(JavaScriptSerializer.Serialize(json, HeroOptions), _serializer.Serialize(json, HeroOptions));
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
        public string Serialize(object? value, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null, Type? declaredType = null)
        {
            throw new NotSupportedException();
        }

        public string Serialize(string json, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null)
        {
            throw new NotSupportedException();
        }
    }
}
