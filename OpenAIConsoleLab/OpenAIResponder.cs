using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace OpenAIConsoleLab;

/// <summary>
/// 封裝 Azure OpenAI Chat Completions 的呼叫細節。
/// 對外只暴露 Ask(prompt)，每次呼叫獨立、不帶對話上下文
/// （每次都附固定的 system message，但不累積歷史）。
/// </summary>
public sealed class OpenAIResponder
{
    // 寫死的 deployment 名稱（非機密）。如與實際 Azure deployment 不符，於此調整。
    private const string DeploymentName = "gpt-5.2";

    // 每次呼叫都附上的固定系統指示。
    private const string SystemPrompt = "你是一位樂於助人的助手。使用繁體中文(zh-TW)對話。";

    private readonly ChatClient _client;

    public OpenAIResponder(string endpoint, string apiKey)
    {
        AzureOpenAIClient azureClient = new(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        _client = azureClient.GetChatClient(DeploymentName);
    }

    /// <summary>送出單句 prompt（同步），回傳模型輸出文字。</summary>
    public string Ask(string prompt)
    {
        ChatCompletionOptions options = new()
        {
            Temperature = 0.7f,
        };

        List<ChatMessage> messages =
        [
            new SystemChatMessage(SystemPrompt),
            new UserChatMessage(prompt),
        ];

        ChatCompletion completion = _client.CompleteChat(messages, options);

        // 防呆：某些情況（content filter、空回應）Content 可能為空。
        return completion.Content.Count > 0 ? completion.Content[0].Text : string.Empty;
    }
}
