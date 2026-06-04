namespace OpenAIConsoleLab;

/// <summary>
/// 從環境變數讀取並驗證 Azure OpenAI 連線設定。
/// </summary>
public sealed class Settings
{
    public string Endpoint { get; }
    public string ApiKey { get; }

    private Settings(string endpoint, string apiKey)
    {
        Endpoint = endpoint;
        ApiKey = apiKey;
    }

    /// <summary>
    /// 以注入的查找函式讀取設定（預設讀真實環境變數）。
    /// </summary>
    public static Settings Load(Func<string, string?>? getValue = null)
    {
        getValue ??= Environment.GetEnvironmentVariable;

        string endpoint = Require(getValue, "AZURE_OPENAI_ENDPOINT");
        string apiKey = Require(getValue, "AZURE_OPENAI_API_KEY");

        return new Settings(endpoint, apiKey);
    }

    private static string Require(Func<string, string?> getValue, string name)
    {
        string? value = getValue(name);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"環境變數 {name} 未設定。");
        return value;
    }
}
