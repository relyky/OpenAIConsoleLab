using OpenAIConsoleLab;

// 從環境變數讀取並驗證設定（缺值會 throw 並指明變數名稱）
Settings settings = Settings.Load();
#if DEBUG
Console.WriteLine($"Endpoint: {settings.Endpoint}");
Console.WriteLine($"ApiKey: {Mask(settings.ApiKey)}");

// 只露前後各 8 碼，中間遮罩，避免完整 key 進 console/log
static string Mask(string value) => value.Length <= 16 ? new string('*', value.Length) : $"{value[..8]}{new string('*', 16)}{value[^8..]}";
#endif

OpenAIResponder responder = new(settings.Endpoint, settings.ApiKey);

// 把真實的 Console 與 responder 接進 REPL 迴圈
Repl.Run(
    readLine: Console.ReadLine,
    write: Console.WriteLine,
    ask: responder.Ask,
    reset: responder.Reset);
