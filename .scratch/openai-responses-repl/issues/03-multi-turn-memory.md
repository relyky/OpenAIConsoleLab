# 03 — OpenAIResponder 多輪記憶 + 滑動視窗

Status: ready-for-agent

## Parent

`.scratch/openai-responses-repl/PRD.md`

## What to build

把 `OpenAIResponder` 從無狀態的單句問答，升級為**有狀態的多輪對話 session**：模型記得整段脈絡，使用者能接續對話（指代、追問）。`Repl` 與其 `ask` 注入契約不變。

- `OpenAIResponder` 內部持有對話歷史 `messages` 串列，建構時放入固定 system message（繁中助手指示）。
- `Ask(prompt)`：把 user prompt 累積進歷史 → 帶**完整歷史**呼叫 `CompleteChat` → 把 assistant 回覆累積進歷史 → 裁切滑動視窗 → 回傳回覆文字。對外 `Ask(string)->string` 簽章不變。
- **滑動視窗**（按輪數）：system message 永遠保留 + 最近 **10 對**問答（共 21 則上限）；超過時裁掉最舊的對話。上限為模組內部常數，可調。不做 token 級估算。
- 保留既有的 Content 防呆、`Temperature = 0.7`、deployment 常數。
- `Program.cs` 串接不變（仍是 `Settings → OpenAIResponder → Repl.Run`）。

> 此切片不含 `/clear` 指令——由 issue 04 接手。

## Acceptance criteria

- [x] 連續對話時模型記得前文：問「我要去巴黎玩」後，接問「第一個景點為什麼讚？」模型能正確理解「第一個」指代前一輪內容。（待使用者以真實 endpoint + key 驗證；累積/帶完整脈絡的機制已就位，見下兩條）
- [x] `OpenAIResponder.Ask(string)->string` 對外簽章不變；`Repl` 與 `Program.cs` 的 `ask` 注入無需改動。
- [x] 對話歷史會累積（每輪 user + assistant 都進 `messages`），每次呼叫帶完整脈絡。
- [x] 聊超過 10 對後仍正常回應：最舊的對話被裁切、system message 始終保留、不因歷史無限膨脹撞 context window。
- [x] `dotnet build` 成功；既有 14 個測試仍綠（`Repl`/`Settings` 不受影響）。

## Blocked by

None - can start immediately
