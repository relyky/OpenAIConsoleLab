# 02 — REPL 殼層：互動迴圈、錯誤處理、exit/空輸入

Status: ready-for-agent

## Parent

`.scratch/openai-responses-repl/PRD.md`

## What to build

把 issue 01 中那句寫死的呼叫，換成完整的互動式 REPL 殼層，建立在既有的 `OpenAIResponder` 之上。`Program.cs` 成為純 I/O 殼，只負責讀寫主控台與流程控制。

- 程式啟動後印一行操作提示（如何輸入問題、輸入 `exit` 離開）。
- `while` 迴圈：
  - 印提示符、`Console.ReadLine()` 讀輸入。
  - 輸入 `exit`（不分大小寫）或 EOF（`null`）→ 跳出迴圈、正常結束。
  - 空輸入 / 純空白 → `continue`，不送 API（不浪費額度）。
  - 其餘輸入 → `try/catch` 包住 `responder.Ask(input)`：成功印 `[ASSISTANT]: {answer}`；失敗印 `[ERROR]: {ex.Message}` 後 `continue`，**不中斷整個 REPL**。
- 每次呼叫獨立、不累積對話上下文（沿用 `OpenAIResponder.Ask` 的既有行為）。

## Acceptance criteria

- [x] 啟動後顯示操作提示。
- [x] 可連續輸入多句問題，每句即時印出 `[ASSISTANT]: ...` 回應。
- [x] 輸入 `exit`（不分大小寫）程式正常結束。
- [x] 空輸入或純空白時跳過，不送 API。
- [x] 故意設錯 key 或 endpoint 時，印出 `[ERROR]: ...` 後 REPL 仍可繼續輸入下一句、不崩潰。
- [x] `Program.cs` 不含 OpenAI SDK 細節（皆透過 `OpenAIResponder`）。

## Blocked by

- `.scratch/openai-responses-repl/issues/01-openai-responder-endpoint.md`
