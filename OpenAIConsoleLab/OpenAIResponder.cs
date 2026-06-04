using System.ClientModel;
using OpenAI;
using OpenAI.Responses;

namespace OpenAIConsoleLab;

/// <summary>
/// 封裝 Azure OpenAI v1 endpoint 的呼叫細節。
/// 對外只暴露 Ask(prompt)，每次呼叫獨立、不帶對話上下文。
/// </summary>
public sealed class OpenAIResponder
{
#pragma warning disable OPENAI001

    // 寫死的 deployment 名稱（非機密）。如與實際 Azure deployment 不符，於此調整。
    private const string DeploymentName = "gpt-5.2";

    private readonly ResponsesClient _client;

    public OpenAIResponder(string endpoint, string apiKey)
    {
        OpenAIClient openAIClient = new(
            credential: new ApiKeyCredential(apiKey),
            options: new OpenAIClientOptions()
            {
                Endpoint = new Uri(endpoint),
            });

        _client = openAIClient.GetResponsesClient();
    }

    /// <summary>送出單句 prompt（同步），回傳模型輸出文字。</summary>
    public string Ask(string prompt)
    {
        CreateResponseOptions options = new()
        {
            Model = DeploymentName,
            InputItems = { ResponseItem.CreateUserMessageItem(prompt) },
            Temperature = (float)0.7,
        };

        var response = _client.CreateResponse(options);
        return response.Value.GetOutputText();
    }

#pragma warning restore OPENAI001
}
