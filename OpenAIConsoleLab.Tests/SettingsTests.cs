using OpenAIConsoleLab;

namespace OpenAIConsoleLab.Tests;

public class SettingsTests
{
    [Fact]
    public void Load_ReturnsEndpointAndApiKey_WhenBothPresent()
    {
        var settings = Settings.Load(name => name switch
        {
            "AZURE_OPENAI_ENDPOINT" => "https://example.openai.azure.com/openai/v1/",
            "AZURE_OPENAI_API_KEY" => "secret-key",
            _ => null,
        });

        Assert.Equal("https://example.openai.azure.com/openai/v1/", settings.Endpoint);
        Assert.Equal("secret-key", settings.ApiKey);
    }

    [Fact]
    public void Load_Throws_WhenEndpointMissing()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Settings.Load(name => name switch
        {
            "AZURE_OPENAI_API_KEY" => "secret-key",
            _ => null,
        }));

        Assert.Contains("AZURE_OPENAI_ENDPOINT", ex.Message);
    }

    [Fact]
    public void Load_Throws_WhenApiKeyMissing()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Settings.Load(name => name switch
        {
            "AZURE_OPENAI_ENDPOINT" => "https://example.openai.azure.com/openai/v1/",
            _ => null,
        }));

        Assert.Contains("AZURE_OPENAI_API_KEY", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Load_Throws_WhenEndpointBlank(string blank)
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Settings.Load(name => name switch
        {
            "AZURE_OPENAI_ENDPOINT" => blank,
            "AZURE_OPENAI_API_KEY" => "secret-key",
            _ => null,
        }));

        Assert.Contains("AZURE_OPENAI_ENDPOINT", ex.Message);
    }
}
