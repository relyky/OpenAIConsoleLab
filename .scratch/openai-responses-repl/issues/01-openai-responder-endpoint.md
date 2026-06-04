# 01 — OpenAIResponder：API key 串接端點、單句問答可運作

Status: ready-for-agent

## Parent

`.scratch/openai-responses-repl/PRD.md`

## What to build

建立串接 Azure OpenAI v1 endpoint 的最小可運作路徑——這是貫穿所有層的第一發 tracer bullet：裝套件、封裝 SDK 細節、跑一句寫死的問答驗證「端點通了、拿得到回應」。

- 新增 `OpenAI` NuGet 套件（含 `OpenAI.Responses`）。**不裝** `Azure.Identity`。
- 建立 **`OpenAIResponder` 深模組**，封裝所有 OpenAI SDK 細節：
  - 建構時接收 endpoint 與 api key（由呼叫端從環境變數讀好後傳入）。
  - 以 `ApiKeyCredential` + `OpenAIClientOptions.Endpoint` 建立 `OpenAIClient`，取得 `ResponsesClient`。
  - 對外介面極簡：`string Ask(string prompt)` —— 組 `CreateResponseOptions`（**同步** `CreateResponse`、deployment 名稱**寫死常數**預設 `gpt-5.2`、`Temperature = 0.7`、單一 user message、不帶上下文），回傳模型輸出文字。
  - `#pragma warning disable/restore OPENAI001` 收在此模組內。
- `Program.cs` 暫時：從環境變數 `AZURE_OPENAI_ENDPOINT`、`AZURE_OPENAI_API_KEY` 讀值（缺值 throw `InvalidOperationException` 並指明變數名稱），建立 `OpenAIResponder`，呼叫一次寫死的 prompt（例如 `"What is the size of France in square miles?"`），印出 `[ASSISTANT]: {answer}`。

> 此切片不含 REPL 迴圈——僅驗證端點打通。REPL 由 issue 02 接手。

## Acceptance criteria

- [x] `OpenAI` 套件已安裝；專案可建置（`dotnet build` 成功）。
- [x] 存在 `OpenAIResponder` 模組，介面為 `Ask(string prompt) -> string`，SDK 細節（client 建立、`#pragma OPENAI001`、deployment 常數、Temperature）皆封裝其中。
- [x] 認證使用 `ApiKeyCredential`；專案未引用 `Azure.Identity`。
- [x] endpoint 與 key 從環境變數讀取；任一缺失時 throw 並指明缺哪個變數。
- [x] 設好環境變數後 `dotnet run`，印出真實 `[ASSISTANT]: ...` 回應。（使用者已以真實 endpoint + key 驗證 OK；註：寫死 prompt 已由 issue 02 的 REPL 迴圈取代）

## Blocked by

None - can start immediately
