# OpenAIConsoleLab

一個輕量、乾淨的 **Azure OpenAI 多輪對話 REPL**——在終端機裡與模型連續對話，每一句都帶完整脈絡，模型記得前文。以 .NET 10 打造，認證與機密走環境變數，核心邏輯由單元測試守護。

## 為什麼用它

- 🗣️ **真・多輪對話**：累積對話歷史、每次帶完整脈絡呼叫，模型能接續指代與追問（「第一個景點為什麼讚？」它懂）。
- 🪟 **滑動視窗，不爆 context**：自動只保留最近 10 對問答（system 指示永遠保留），聊再久也不會撞模型上限。
- ⌨️ **簡潔的 slash 指令**：`/clear` 隨時清空對話重新開始、`/exit` 乾淨離開。
- 🔐 **機密零外洩**：endpoint 與 API key 只從環境變數讀取，原始碼不含任何憑證。
- 🧩 **乾淨可測的架構**：對話狀態封裝在深模組後，純邏輯（設定讀取、視窗裁切、指令分派）皆有單元測試覆蓋。
- 🛡️ **穩健**：單句呼叫失敗會印出錯誤並繼續，不會讓整個 REPL 崩潰。

## 快速開始

需求：[.NET 10 SDK](https://dotnet.microsoft.com/) 與一組 Azure OpenAI 資源（endpoint + API key）。

設定環境變數（PowerShell）：

```powershell
$env:AZURE_OPENAI_ENDPOINT = "https://<your-resource>.openai.azure.com/"
$env:AZURE_OPENAI_API_KEY  = "<your-api-key>"
```

> `AZURE_OPENAI_ENDPOINT` 使用**資源根 endpoint**（不帶 `/openai/v1/`）。

執行：

```powershell
dotnet run --project OpenAIConsoleLab
```

啟動後即可逐句輸入問題：

```
輸入問題並按 Enter（/clear 清空對話、/exit 離開）：
> 我要去巴黎玩，推薦三個景點
[ASSISTANT]: ...（模型回應）...
> 第一個為什麼值得去？
[ASSISTANT]: ...（模型記得「第一個」指什麼）...
> /clear
已清空對話
> /exit
```

## 指令

| 指令 | 作用 |
| --- | --- |
| `/exit` | 結束程式（不分大小寫） |
| `/clear` | 清空對話歷史，重新開始（不分大小寫） |
| （空輸入） | 跳過，不送 API |

## 架構

職責清楚的小模組，深的封裝在簡單介面後：

| 模組 | 職責 |
| --- | --- |
| `Settings` | 從環境變數讀取並驗證 endpoint / API key（缺值時明確報錯） |
| `OpenAIResponder` | 有狀態的對話 session：封裝 Azure OpenAI Chat Completions、累積歷史、滑動視窗、`Reset()` |
| `ConversationWindow` | 滑動視窗裁切的純函式（保留 system + 最近 N 對） |
| `Repl` | 互動迴圈與指令分派；透過注入函式與 Console / SDK 解耦 |
| `Program` | 組裝上述模組並接上真實 Console |

## 測試

純邏輯（設定讀取、視窗裁切、指令分派）皆有單元測試；打真實 API 的部分採手動驗證。

```powershell
dotnet test
```

## 技術棧

- .NET 10（C#，top-level statements）
- [Azure.AI.OpenAI](https://www.nuget.org/packages/Azure.AI.OpenAI)（Chat Completions）
- xUnit
