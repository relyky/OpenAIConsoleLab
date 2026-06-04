using OpenAIConsoleLab;

// 從環境變數讀取並驗證設定（缺值會 throw 並指明變數名稱）
Settings settings = Settings.Load();

OpenAIResponder responder = new(settings.Endpoint, settings.ApiKey);

// 把真實的 Console 與 responder 接進 REPL 迴圈
Repl.Run(
    readLine: Console.ReadLine,
    write: Console.WriteLine,
    ask: responder.Ask);
