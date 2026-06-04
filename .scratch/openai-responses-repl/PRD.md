# PRD: Azure OpenAI 多輪對話 REPL

Status: ready-for-agent

## Problem Statement

我（使用者）有一個串接 Azure OpenAI 的互動式 REPL（`OpenAIConsoleLab`），但目前每句問題都是**獨立**的——模型不記得上一句，無法接續對話（問「第一個景點為什麼讚？」它不知道「第一個」指什麼）。我想要一個能**多輪連續對話**的工具：模型記得整段脈絡，我能自然地接話。

## Solution

把 REPL 從「每句獨立」升級為**多輪累積對話**：每輪的 user 問題與 assistant 回答都累積進對話歷史，每次呼叫都帶完整脈絡送給模型，模型因此記得前文。為避免歷史無限膨脹撞 context window，採**滑動視窗**只保留最近若干輪。提供 `/clear` 指令隨時清空對話、重新開始。認證、機密、I/O 殼的既有設計不變。對話狀態封裝在 `OpenAIResponder` 模組內（它從無狀態工具升級為有狀態的對話 session），REPL 殼層只負責讀寫主控台與指令分派。

## User Stories

1. 作為一個 lab 使用者，我想要程式從環境變數讀取 endpoint 與 API key，以便機密不會被 commit 進 git。
2. 作為一個 lab 使用者，我想要在環境變數未設定時得到清楚的錯誤訊息（明確指出缺哪個變數），以便我能快速修正設定。
3. 作為一個 lab 使用者，我想要程式以 API key（而非 Azure Entra ID 登入）認證，以便我不需要在開發機上做 `az login` 或處理 Azure 角色權限。
4. 作為一個 lab 使用者，我想要程式啟動後顯示一行操作提示，以便我知道可以開始輸入問題、以及如何離開。
5. 作為一個 lab 使用者，我想要一個 REPL 迴圈讓我一句一句輸入問題，以便我能反覆測試不同的 prompt。
6. 作為一個 lab 使用者，我想要每句輸入即時送出並印出模型回應（標示為 `[ASSISTANT]:`），以便我能立刻看到結果。
7. 作為一個 lab 使用者，我想要每次呼叫都帶**完整對話脈絡**（先前各輪的問答），以便模型記得前文、我能接續對話（指代、追問）。
8. 作為一個 lab 使用者，我想要輸入 `/exit` 時程式正常結束，以便我能乾淨地離開。
9. 作為一個 lab 使用者，我想要直接按 Enter（空輸入）時程式跳過、不送 API，以便不浪費呼叫額度。
10. 作為一個 lab 使用者，我想要某一句呼叫失敗時（key 錯、endpoint 錯、網路斷、rate limit、model 名稱錯）程式印出錯誤訊息並繼續迴圈，以便單次失敗不會讓整個 REPL 崩潰。
11. 作為一個 lab 使用者，我想要對話邏輯封裝在一個 `OpenAIResponder` 模組後面（介面如 `Ask(prompt) -> text`），以便日後抽換 SDK 細節或改認證方式時不必動到 REPL 程式碼。
12. 作為一個 lab 使用者，我想要使用寫死於程式碼的 deployment 名稱常數，以便不必額外管理一個環境變數（deployment 名稱非機密）。
13. 作為一個 lab 使用者，我想要 `Temperature` 維持 `0.7`，以便回應行為穩定。
14. 作為一個 lab 使用者，我想要對話歷史有**滑動視窗**上限（只保留最近若干輪），以便聊很久也不會無限膨脹撞 context window 上限。
15. 作為一個 lab 使用者，我想要輸入 `/clear` 指令時清空整個對話歷史並收到提示，以便我能隨時重新開始一段全新對話。
16. 作為一個 lab 使用者，我想要每輪對話都附固定的繁中助手 system 指示，以便模型回應風格穩定（用繁體中文）。

## Implementation Decisions

**模組切分**

- **`OpenAIResponder`（深模組，有狀態對話 session）**：封裝 Azure OpenAI SDK 與**對話歷史**。內部持有一個 `messages` 串列，建構時放入固定 system message。`Ask(prompt)`：把 user prompt 累積進歷史 → 帶完整歷史呼叫 `CompleteChat` → 把 assistant 回覆累積進歷史 → 裁切滑動視窗 → 回傳回覆文字。對外 `Ask(string)->string` 簽章不變。新增 `Reset()`：把歷史清回只剩 system message。deployment 常數、`Temperature`、滑動視窗上限都收在此模組內。建構時接收 endpoint 與 api key。
- **`Repl` 殼層**：負責印操作提示、`while` 迴圈讀輸入、指令分派（`/exit` 離開、`/clear` 清空、空輸入跳過）、`try/catch` 包住 `Ask()` 失敗印 `[ERROR]:` 後 `continue`、印 `[ASSISTANT]:`。透過注入函式與 Console/SDK 解耦：`readLine` / `write` / `ask` / **`reset`**（新增，`/clear` 指令呼叫它）。此層為 I/O 殼，不做業務邏輯。
- **`Program.cs`**：讀環境變數、建立 `OpenAIResponder`、把真實 `Console` 與 `responder.Ask` / `responder.Reset` 接進 `Repl.Run`。

**對話歷史與指令**

- 對話歷史**累積**：每輪 user + assistant 都進 `messages`，每次呼叫帶完整脈絡。
- **滑動視窗**：system message 永遠保留 + 最近 **10 對**問答（共 21 則上限）；超過時裁掉最舊的對話。**按輪數**裁切，不做 token 級估算。
- **`/clear` 指令**：由 `Repl` 明確攔截（與 `/exit` 同類），呼叫注入的 `reset()`、印一行「已清空對話」、continue。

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
- 每次呼叫帶**完整對話歷史**（system + 累積的多輪問答），模型記得前文。
- deployment 名稱**寫死成常數**（預設 `gpt-5.2`，實作時需與實際 Azure deployment 對齊）。
- `Temperature = 0.7`（若 deployment 模型不支援自訂 temperature 而回 400，再回頭調整）。

**套件**

- 使用 `Azure.AI.OpenAI`（帶入 `AzureOpenAIClient`、`ChatClient` 與 `OpenAI.Chat.*`）。**不裝** `Azure.Identity`。

## Testing Decisions

- **`Repl` 的指令分派以 TDD 驅動**（純邏輯、有分支、可注入函式測試）：既有 `/exit` / 空輸入 / 錯誤後繼續測試需補上新增的 `reset` 引數；新增 `/clear` 行為測試——輸入 `/clear` → 呼叫 `reset`、不呼叫 `ask`；`/clear` 不分大小寫；/clear 後印「已清空對話」；/clear 後迴圈繼續。prior art：既有 `ReplTests`（注入 `readLine`/`write`/`ask` 假函式）。
- **`OpenAIResponder` 不寫自動化測試**：累積、滑動視窗裁切、`Reset` 雖是狀態邏輯，但 `Ask` 內嵌真實 `CompleteChat` 呼叫，無打真實 API 就無法測完整路徑；而打真實 API 的測試不穩定且消耗額度。改採手動 end-to-end 驗證記憶與裁切。
- 好測試的原則：只驗證外部可觀察行為，不綁實作細節。

## Out of Scope

- 不引入 `appsettings.json` / `Microsoft.Extensions.Configuration` / User Secrets（機密只走環境變數）。
- 不做 token 級裁切（滑動視窗僅按**輪數**，不估算 token）。
- 對話歷史不持久化（記憶體中，程式結束即消失）。
- 不做 async、不做 streaming、不做錯誤分類處理（例如針對 401 / 429 給不同提示）。
- 不引入 `Azure.Identity` 或 Entra ID token 認證。
- 不建立 `CONTEXT.md` 或 ADR。
- 不為 `OpenAIResponder` 寫自動化測試（僅 `Repl` 指令分派以 TDD 驅動）。

## Further Notes

- 本 PRD 為功能演進：原規格為「每句獨立、無記憶」（已實作並 commit），使用者改變主意要多輪累積對話。此版推翻原 User Story #7。
- 多輪累積上下文的程式骨架（`messages` 累積 + `AssistantChatMessage` 回填 + 滑動視窗 + `Reset`）由使用者提供的 Azure.AI.OpenAI 參考範例與一支丟棄式 prototype 驗證確立。
- `/clear` 指令的接法（`Repl` 明示注入 `reset` vs 藏在 `Program` lambda）經 prototype 比較後，採「`Repl` 明示」以求指令語意清晰、可測。
- 滑動視窗上限預設 10 對（system + 最近 20 則）；可於實作時於 `OpenAIResponder` 內部常數調整。
- 對話歷史是有狀態的，`OpenAIResponder` 因此非 thread-safe；本 lab 為單執行緒 REPL，無虞。
