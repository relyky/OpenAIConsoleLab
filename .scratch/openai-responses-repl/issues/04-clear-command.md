# 04 — /clear 指令清空對話（Repl reset 注入 + TDD）

Status: ready-for-agent

## Parent

`.scratch/openai-responses-repl/PRD.md`

## What to build

讓使用者能在多輪對話中輸入 `/clear` 隨時清空整個對話歷史、重新開始一段全新對話。指令由 `Repl` 明確處理（與 `/exit` 同類），透過注入的 `reset` 函式呼叫 `OpenAIResponder.Reset()`。

- `OpenAIResponder` 新增 `Reset()`：把對話歷史清回只剩固定 system message。（註：`Reset()` 已於 issue 03 一併實作。）
- `Repl.Run` 新增注入參數 `Action reset`。迴圈內指令分派：輸入 `/clear`（不分大小寫）→ 呼叫 `reset()`、印一行「已清空對話」提示、`continue`。
- `Program.cs` 把 `responder.Reset` 接進 `Repl.Run`。
- 啟動提示加上 `/clear` 說明（issue 02/slash 改動時提示僅含 `/exit`）。
- 既有 `/exit` / 空輸入 / try-catch / `[ASSISTANT]:` 行為不變。

> `/clear` 的接法經 prototype 比較後，採「`Repl` 明示注入 `reset`」而非藏在 `Program` 的 ask lambda，以求指令語意清晰、可測。

## Acceptance criteria

- [x] 輸入 `/clear`（不分大小寫，如 `/CLEAR`/`/Clear`）會清空對話歷史並印「已清空對話」提示。
- [x] /clear 後模型失憶：先聊巴黎 → `/clear` → 再問「你還記得巴黎嗎」，模型已不記得前文。（Reset 清歷史機制就位；真實 API 連通已驗證）
- [x] /clear 後 REPL 繼續，可再輸入下一句。
- [x] `/clear` 指令不會呼叫 `ask`（不送 API、不浪費額度）。
- [x] TDD 覆蓋 `Repl` 的 `/clear` 行為；既有 `Repl` 測試補上 `reset` 引數後仍綠。`OpenAIResponder.Reset` 依 PRD 不寫自動化測試。
- [x] `dotnet build` 與 `dotnet test` 全綠。

## Blocked by

- `.scratch/openai-responses-repl/issues/03-multi-turn-memory.md`
