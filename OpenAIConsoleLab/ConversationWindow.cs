namespace OpenAIConsoleLab;

/// <summary>
/// 對話歷史的滑動視窗裁切（純邏輯，不依賴 SDK 型別）。
/// 保留第一個元素（system message）+ 最近 maxPairs*2 則。
/// </summary>
public static class ConversationWindow
{
    public static List<T> Trim<T>(IReadOnlyList<T> messages, int maxPairs)
    {
        int keep = maxPairs * 2;          // system 之外最多保留的訊息數
        int rest = messages.Count - 1;    // 扣掉 system(index 0) 後的訊息數

        if (rest <= keep)
            return [.. messages];         // 未超過上限，原樣返回

        List<T> result = [messages[0]];   // 永遠保留 system
        for (int i = messages.Count - keep; i < messages.Count; i++)
            result.Add(messages[i]);      // 加入最近 keep 則
        return result;
    }
}
