using Azure;
using Azure.AI.OpenAI;
using Azure.AI.OpenAI.Chat;
using OpenAI.Chat;
using OpenAIConsoleLab;


// 從環境變數讀取並驗證設定（缺值會 throw 並指明變數名稱）
Settings settings = Settings.Load();
#if DEBUG
Console.WriteLine($"Endpoint: {settings.Endpoint}");
Console.WriteLine($"ApiKey: {Mask(settings.ApiKey)}");

// 只露前後各 8 碼，中間遮罩，避免完整 key 進 console/log
static string Mask(string value) => value.Length <= 16 ? new string('*', value.Length) : $"{value[..8]}{new string('*', 16)}{value[^8..]}";
#endif

var endpoint = new Uri("https://irris-test-openapi.openai.azure.com/");
var deploymentName = "gpt-5.2";
var apiKey = settings.ApiKey;

AzureOpenAIClient azureClient = new(
    endpoint,
    new AzureKeyCredential(apiKey));
ChatClient chatClient = azureClient.GetChatClient(deploymentName);

var requestOptions = new ChatCompletionOptions();

List<ChatMessage> messages = new List<ChatMessage>()
{
    new SystemChatMessage("你是一位樂於助人的助手。使用繁體中文對話。"),
    new UserChatMessage("我要去日本玩, 推薦三個地點。"),
};

var response = chatClient.CompleteChat(messages, requestOptions);
System.Console.WriteLine(response.Value.Content[0].Text);

Console.WriteLine("PASS. Press enter to exit.");
Console.ReadLine();

//OpenAIResponder responder = new(settings.Endpoint, settings.ApiKey);

//// 把真實的 Console 與 responder 接進 REPL 迴圈
//Repl.Run(
//    readLine: Console.ReadLine,
//    write: Console.WriteLine,
//    ask: responder.Ask);
