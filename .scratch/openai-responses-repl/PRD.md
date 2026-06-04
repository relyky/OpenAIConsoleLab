# PRD: OpenAI Responses 互動式 REPL（Azure v1 endpoint）

Status: ready-for-agent

## Problem Statement

我（使用者）拿到了一組 Azure OpenAI 的端點資源（endpoint URL + API key），但目前 `OpenAIConsoleLab` 還是一個只印 `Hello, World!` 的空 .NET 10.0 console app。我想要一個能反覆操作的工具：輸入一句問題，立即從模型拿到回應，藉此驗證端點是否打通、並隨手玩 OpenAI Responses API。

## Solution

把 OpenAI 呼叫整合進這個 console app，做成一個**互動式 REPL**：程式啟動後，我可以一句一句輸入問題，每句都即時印出模型回應；輸入 `exit` 離開。認證走 **API key**，endpoint 與 key 從**環境變數**讀取，原始碼不出現任何機密。OpenAI 呼叫邏輯封裝在一個簡潔、可獨立替換的 `OpenAIResponder` 模組後面，REPL 殼層只負責讀寫主控台。

## User Stories

1. 作為一個 lab 使用者，我想要程式從環境變數讀取 endpoint 與 API key，以便機密不會被 commit 進 git。
2. 作為一個 lab 使用者，我想要在環境變數未設定時得到清楚的錯誤訊息（明確指出缺哪個變數），以便我能快速修正設定。
3. 作為一個 lab 使用者，我想要程式以 API key（而非 Azure Entra ID 登入）認證，以便我不需要在開發機上做 `az login` 或處理 Azure 角色權限。
4. 作為一個 lab 使用者，我想要程式啟動後顯示一行操作提示，以便我知道可以開始輸入問題、以及如何離開。
5. 作為一個 lab 使用者，我想要一個 REPL 迴圈讓我一句一句輸入問題，以便我能反覆測試不同的 prompt。
6. 作為一個 lab 使用者，我想要每句輸入即時送出並印出模型回應（標示為 `[ASSISTANT]:`），以便我能立刻看到結果。
7. 作為一個 lab 使用者，我想要每次呼叫都是獨立的（不帶先前對話上下文），以便每句問題的行為單純、可預期。
8. 作為一個 lab 使用者，我想要輸入 `exit` 時程式正常結束，以便我能乾淨地離開。
9. 作為一個 lab 使用者，我想要直接按 Enter（空輸入）時程式跳過、不送 API，以便不浪費呼叫額度。
10. 作為一個 lab 使用者，我想要某一句呼叫失敗時（key 錯、endpoint 錯、網路斷、rate limit、model 名稱錯）程式印出錯誤訊息並繼續迴圈，以便單次失敗不會讓整個 REPL 崩潰。
11. 作為一個 lab 使用者，我想要 OpenAI 呼叫邏輯封裝在一個 `OpenAIResponder` 模組後面（介面如 `Ask(prompt) -> text`），以便日後抽換 SDK 細節或改認證方式時不必動到 REPL 程式碼。
12. 作為一個 lab 使用者，我想要使用寫死於程式碼的 deployment 名稱常數，以便不必額外管理一個環境變數（deployment 名稱非機密）。
13. 作為一個 lab 使用者，我想要 `Temperature` 維持 `0.7`，以便回應行為與我提供的原始範例一致。

## Implementation Decisions

**模組切分**

- **`OpenAIResponder`（深模組）**：封裝 Azure OpenAI SDK 的所有細節——以 `AzureKeyCredential` 建立 `AzureOpenAIClient`、取得 `ChatClient`、組 `ChatCompletionOptions`、呼叫 `CompleteChat`、抽出輸出文字。每次呼叫附固定 system message（繁中助手指示）+ 單句 user prompt，不累積上下文。對外介面極簡：給一個 prompt 字串，回傳模型答案字串（例如 `string Ask(string prompt)`）。deployment 常數、`Temperature` 設定都收在此模組內。建構時接收 endpoint 與 api key（由 `Program` 從環境變數讀好後傳入）。
- **REPL 殼層（`Program.cs`）**：負責讀環境變數、建立 `OpenAIResponder`、印操作提示、`while` 迴圈讀 `Console.ReadLine()`、判斷 `exit` / 空輸入、`try/catch` 包住 `Ask()` 呼叫並在失敗時印 `[ERROR]: {message}` 後 `continue`、印出 `[ASSISTANT]: {answer}`。此層為 I/O 殼，不做業務邏輯。

**認證與機密**

- 認證採 **API key**（`ApiKeyCredential`），**不引入** `Azure.Identity` / `DefaultAzureCredential` / `BearerTokenPolicy`。
- endpoint 與 key 一律從**環境變數**讀取，缺值時 throw `InvalidOperationException` 並指明變數名稱。

**環境變數契約**

| 變數名稱 | 用途 |
| --- | --- |
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI 資源根 endpoint（形如 `https://<resource>.openai.azure.com/`；`AzureOpenAIClient` 吃根格式，不帶 `/openai/v1/`） |
| `AZURE_OPENAI_API_KEY` | API key（機密） |

**呼叫行為**

- **同步** 呼叫 `CompleteChat`（非 async）。
- 每次呼叫**獨立、不累積對話上下文**；但每次都附固定 system message（繁中助手指示）。
- deployment 名稱**寫死成常數**（預設 `gpt-5.2`，實作時需與實際 Azure deployment 對齊）。
- `Temperature = 0.7`（若 deployment 模型不支援自訂 temperature 而回 400，再回頭調整）。

**套件**

- 使用 `Azure.AI.OpenAI`（帶入 `AzureOpenAIClient`、`ChatClient` 與 `OpenAI.Chat.*`）。**不裝** `Azure.Identity`。

## Testing Decisions

- **不寫自動化測試**。本功能每次呼叫都打真實 Azure OpenAI API，mock 後的測試只能驗證 SDK 是否被以特定參數呼叫（屬實作細節，非外部行為），價值有限；而打真實 API 的測試不穩定且消耗額度。
- 驗證改採**手動 end-to-end**：設好環境變數後 `dotnet run`，輸入一句問題確認得到 `[ASSISTANT]:` 回應；故意設錯 key/endpoint 確認印出 `[ERROR]:` 後 REPL 仍可繼續；輸入 `exit` 確認正常離開。
- 好測試的原則（供日後若擴充時參考）：只驗證外部可觀察行為，不綁實作細節。目前 codebase 無既有測試可作 prior art。

## Out of Scope

- 不引入 `appsettings.json` / `Microsoft.Extensions.Configuration` / User Secrets（機密只走環境變數）。
- 不保留對話上下文 / 多輪記憶。
- 不做 async、不做 streaming、不做錯誤分類處理（例如針對 401 / 429 給不同提示）。
- 不引入 `Azure.Identity` 或 Entra ID token 認證。
- 不建立 `CONTEXT.md` 或 ADR（此整合未引入新領域術語，亦無難以反轉的架構取捨）。
- 不寫自動化測試。

## Further Notes

- 使用者原始參考範例採 `DefaultAzureCredential` + `BearerTokenPolicy`（Entra ID 認證）；經 grilling 確認實際拿到的是 endpoint + API key，故改用更單純的 `ApiKeyCredential`，並移除所有 Azure.Identity 依賴。
- `ApiKeyCredential` 位於 `System.ClientModel` 命名空間，隨 `OpenAI` 套件帶入。
- 實作時若 `OpenAI` 套件當前版本的公開 API 形狀與參考骨架略有出入（建構多載等），以套件實際 API 為準微調，整體結構不變。
- 專案為 .NET 10.0 console app，目前僅 `OpenAIConsoleLab/Program.cs`（`Hello, World!`），無既有套件與設定檔。
