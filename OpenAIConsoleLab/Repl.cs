namespace OpenAIConsoleLab;

/// <summary>
/// 互動式 REPL 迴圈的純邏輯，與 Console 及 SDK 解耦（透過注入函式）。
/// </summary>
public static class Repl
{
    public static void Run(
        Func<string?> readLine,
        Action<string> write,
        Func<string, string> ask,
        Action reset)
    {
        write("輸入問題並按 Enter（/clear 清空對話、/exit 離開）：");

        while (true)
        {
            string? input = readLine();

            if (input is null || input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
                break;

            if (input.Equals("/clear", StringComparison.OrdinalIgnoreCase))
            {
                reset();
                write("已清空對話");
                continue;
            }

            if (string.IsNullOrWhiteSpace(input))
                continue;

            try
            {
                string answer = ask(input);
                write($"[ASSISTANT]: {answer}");
            }
            catch (Exception ex)
            {
                write($"[ERROR]: {ex.Message}");
            }
        }
    }
}
