using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace OpenAIConsoleLab;

/// <summary>
/// 封裝 Azure OpenAI Chat Completions 的呼叫細節，並持有對話歷史。
/// 有狀態的對話 session：每次 Ask 累積問答、帶完整脈絡呼叫，
/// 模型因此記得前文。歷史以滑動視窗限制長度（system 永遠保留）。
/// </summary>
public sealed class OpenAIResponder
{
    // 寫死的 deployment 名稱（非機密）。如與實際 Azure deployment 不符，於此調整。
    private const string DeploymentName = "gpt-5.2";

    // 固定的系統指示，永遠是歷史的第一則、不會被裁切。
    private const string SystemPrompt = "你是一位樂於助人的助手。使用繁體中文(zh-TW)對話。";

    // 滑動視窗：system 之外，最多保留最近 MaxPairs 對問答。
    private const int MaxPairs = 10;

    private readonly ChatClient _client;
    private readonly List<ChatMessage> _messages =
    [
        new SystemChatMessage(SystemPrompt),
    ];

    public OpenAIResponder(string endpoint, string apiKey)
    {
        AzureOpenAIClient azureClient = new(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        _client = azureClient.GetChatClient(DeploymentName);
    }

    /// <summary>送出一句 prompt（同步），帶完整對話歷史，回傳模型輸出文字。</summary>
    public string Ask(string prompt)
    {
        ChatCompletionOptions options = new()
        {
            Temperature = 0.7f,
        };

        _messages.Add(new UserChatMessage(prompt));

        ChatCompletion completion = _client.CompleteChat(_messages, options);

        // 防呆：某些情況（content filter、空回應）Content 可能為空。
        string answer = completion.Content.Count > 0 ? completion.Content[0].Text : string.Empty;

        _messages.Add(new AssistantChatMessage(answer));

        // 套用滑動視窗，避免歷史無限膨脹撞 context window。
        List<ChatMessage> trimmed = ConversationWindow.Trim(_messages, MaxPairs);
        _messages.Clear();
        _messages.AddRange(trimmed);

        return answer;
    }

    /// <summary>清空對話歷史，重置回只剩 system message。</summary>
    public void Reset()
    {
        _messages.Clear();
        _messages.Add(new SystemChatMessage(SystemPrompt));
    }
}
