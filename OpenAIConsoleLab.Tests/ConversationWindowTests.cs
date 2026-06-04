using OpenAIConsoleLab;

namespace OpenAIConsoleLab.Tests;

public class ConversationWindowTests
{
    [Fact]
    public void Trim_ReturnsAll_WhenUnderLimit()
    {
        // system(0) + 2 對問答 = 5 則，上限 maxPairs=3（=6 則 + system）→ 未滿，不裁
        var messages = new[] { "system", "u1", "a1", "u2", "a2" };

        var result = ConversationWindow.Trim(messages, maxPairs: 3);

        Assert.Equal(messages, result);
    }

    [Fact]
    public void Trim_ReturnsAll_WhenExactlyAtLimit()
    {
        // system(1) + 3 對(6) = 7 則，maxPairs=3 → 剛好，不裁
        var messages = new[] { "system", "u1", "a1", "u2", "a2", "u3", "a3" };

        var result = ConversationWindow.Trim(messages, maxPairs: 3);

        Assert.Equal(messages, result);
    }

    [Fact]
    public void Trim_KeepsSystemAndRecentPairs_WhenOverLimit()
    {
        // system(1) + 4 對(8) = 9 則，maxPairs=2（=4 則 + system）→ 超過
        // 應保留 system + 最近 2 對（u3,a3,u4,a4），裁掉最舊的 u1,a1,u2,a2
        var messages = new[] { "system", "u1", "a1", "u2", "a2", "u3", "a3", "u4", "a4" };

        var result = ConversationWindow.Trim(messages, maxPairs: 2);

        Assert.Equal(new[] { "system", "u3", "a3", "u4", "a4" }, result);
    }

    [Fact]
    public void Trim_ReturnsSingle_WhenOnlySystem()
    {
        // 邊界：只有 system 一則，不應爆掉
        var messages = new[] { "system" };

        var result = ConversationWindow.Trim(messages, maxPairs: 3);

        Assert.Equal(new[] { "system" }, result);
    }
}
