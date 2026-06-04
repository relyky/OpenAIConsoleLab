# OpenAIConsoleLab

## Agent skills

### Issue tracker

Issues live as markdown files under `.scratch/<feature>/` in this repo (local-markdown, no remote). See `docs/agents/issue-tracker.md`.

### Triage labels

Five canonical triage roles, each using its default string. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context — one `CONTEXT.md` + `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Git

Commit 直接進 `main` 分支，不要自動開 feature 分支。仍須排除執行期/lock 檔、不用 `git add .`、未經要求不 `git push`。

**切勿 commit 機密**（API key、endpoint、token 等）。Commit 前確認 staged 內容不含寫死的憑證；機密一律走環境變數。`Settings.cs` 可能含本機測試暫時寫死的 key，務必排除。
