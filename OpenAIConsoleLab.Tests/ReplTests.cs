using OpenAIConsoleLab;

namespace OpenAIConsoleLab.Tests;

public class ReplTests
{
    // 用一序列輸入餵 readLine，逐次回傳，耗盡後回 null（模擬 EOF）。
    private static Func<string?> InputsFrom(params string?[] inputs)
    {
        var queue = new Queue<string?>(inputs);
        return () => queue.Count > 0 ? queue.Dequeue() : null;
    }

    [Fact]
    public void Run_PrintsPrompt_OnStart()
    {
        var outputs = new List<string>();

        Repl.Run(
            readLine: InputsFrom("/exit"),
            write: outputs.Add,
            ask: _ => "answer",
            reset: () => { });

        Assert.NotEmpty(outputs);
    }

    [Fact]
    public void Run_PrintsAssistantAnswer_ForNormalInput()
    {
        var outputs = new List<string>();

        Repl.Run(
            readLine: InputsFrom("hello", "/exit"),
            write: outputs.Add,
            ask: _ => "world",
            reset: () => { });

        Assert.Contains("[ASSISTANT]: world", outputs);
    }

    [Fact]
    public void Run_StopsAtExit_WithoutProcessingFurtherInput()
    {
        var asked = new List<string>();

        Repl.Run(
            readLine: InputsFrom("/exit", "should-not-be-asked"),
            write: _ => { },
            ask: prompt => { asked.Add(prompt); return "x"; },
            reset: () => { });

        Assert.Empty(asked);
    }

    [Fact]
    public void Run_StopsOnEof()
    {
        // readLine 直接回 null（EOF）：Run 應正常返回，不丟例外、不無限迴圈。
        Repl.Run(
            readLine: () => null,
            write: _ => { },
            ask: _ => "x",
            reset: () => { });
    }

    [Theory]
    [InlineData("/EXIT")]
    [InlineData("/Exit")]
    [InlineData("/ExIt")]
    public void Run_TreatsExitCaseInsensitively(string exitWord)
    {
        var asked = new List<string>();

        Repl.Run(
            readLine: InputsFrom(exitWord, "should-not-be-asked"),
            write: _ => { },
            ask: prompt => { asked.Add(prompt); return "x"; },
            reset: () => { });

        Assert.Empty(asked);
    }

    [Fact]
    public void Run_SkipsBlankInput_WithoutCallingAsk()
    {
        var asked = new List<string>();

        Repl.Run(
            readLine: InputsFrom("", "   ", "/exit"),
            write: _ => { },
            ask: prompt => { asked.Add(prompt); return "x"; },
            reset: () => { });

        Assert.Empty(asked);
    }

    [Fact]
    public void Run_PrintsError_AndContinues_WhenAskThrows()
    {
        var outputs = new List<string>();

        Repl.Run(
            readLine: InputsFrom("boom", "ok", "/exit"),
            write: outputs.Add,
            ask: prompt =>
            {
                if (prompt == "boom")
                    throw new InvalidOperationException("kaboom");
                return "fine";
            },
            reset: () => { });

        Assert.Contains("[ERROR]: kaboom", outputs);
        // 錯誤後仍繼續處理下一句 → 沒中斷整個 REPL
        Assert.Contains("[ASSISTANT]: fine", outputs);
    }

    [Fact]
    public void Run_CallsReset_OnClearCommand()
    {
        int resetCount = 0;

        Repl.Run(
            readLine: InputsFrom("/clear", "/exit"),
            write: _ => { },
            ask: _ => "x",
            reset: () => resetCount++);

        Assert.Equal(1, resetCount);
    }

    [Fact]
    public void Run_DoesNotCallAsk_OnClearCommand()
    {
        var asked = new List<string>();

        Repl.Run(
            readLine: InputsFrom("/clear", "/exit"),
            write: _ => { },
            ask: prompt => { asked.Add(prompt); return "x"; },
            reset: () => { });

        Assert.Empty(asked);
    }

    [Fact]
    public void Run_PrintsConfirmation_OnClearCommand()
    {
        var outputs = new List<string>();

        Repl.Run(
            readLine: InputsFrom("/clear", "/exit"),
            write: outputs.Add,
            ask: _ => "x",
            reset: () => { });

        Assert.Contains("已清空對話", outputs);
    }

    [Theory]
    [InlineData("/CLEAR")]
    [InlineData("/Clear")]
    [InlineData("/ClEaR")]
    public void Run_TreatsClearCaseInsensitively(string clearWord)
    {
        int resetCount = 0;

        Repl.Run(
            readLine: InputsFrom(clearWord, "/exit"),
            write: _ => { },
            ask: _ => "x",
            reset: () => resetCount++);

        Assert.Equal(1, resetCount);
    }

    [Fact]
    public void Run_ContinuesAfterClear()
    {
        var outputs = new List<string>();

        Repl.Run(
            readLine: InputsFrom("/clear", "hi", "/exit"),
            write: outputs.Add,
            ask: prompt => prompt == "hi" ? "answered" : "x",
            reset: () => { });

        // /clear 後仍處理下一句 → 沒中斷迴圈
        Assert.Contains("[ASSISTANT]: answered", outputs);
    }
}
