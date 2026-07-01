# Local LLM Benchmark Report — Ornith:9B

## 1. Benchmark Context

| Field | Value |
|---|---|
| Model under test | `ornith:9b` |
| Execution interface | Codex |
| Test scenario | Implementing the “Add Movie” feature |
| Main prompt source | `AddMoviePrompt.txt` |
| Warm-up prompt | `Hello` |
| Timestamp format | `HH:MM` — hours and minutes |
| Number of attempts | 4 |
| Final result | Failed — the model did not complete a usable implementation |
| Goal of the benchmark | Evaluate how the local model behaves during a practical coding task: project discovery, planning, tool usage, ability to proceed with implementation, stability, and failure modes. |

## 2. Run Preparation

Before starting the actual benchmark, Codex was launched and the first prompt was intentionally minimal:

```text
Hello
```

The purpose of this warm-up prompt was to fully load the model into VRAM before starting the real benchmark task.

The second prompt was the actual implementation prompt loaded from:

```text
AddMoviePrompt.txt
```

## 3. Test Attempts Overview

| Attempt | Result | Main Failure Mode |
|---:|---|---|
| 1 | Failed | The model entered a repeated planning loop. |
| 2 | Failed | The model got stuck trying to call an unknown MCP server: `code-index`. |
| 3 | Failed | The model started reading the project, then stopped and answered the previous `Hello` prompt instead of the actual task. |
| 4 | Failed | The model again got stuck trying to call the unknown MCP server `code-index`. |

## 4. Attempt 1 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:02` | 2 minutes | The model started analyzing the code very quickly. In practice, it began reading project files after only a few seconds. |
| `00:04` | 4 minutes | First outline of the plan appeared. The model started updating the plan frequently, roughly every several to several dozen seconds. |
| `00:15` | 15 minutes | The model entered a loop. It kept updating the plan with the same steps instead of progressing toward implementation. |

### Attempt 1 Outcome

| Result | Status |
|---|---|
| Project analysis started | ✅ Yes |
| Initial plan created | ✅ Yes |
| Implementation started | ❌ No meaningful progress observed |
| Failure mode | Repeated plan updates with the same steps |
| Manual intervention required | ✅ Yes |
| Attempt status | Failed |

## 5. Attempt 2 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:04` | 4 minutes | The model got stuck trying to call an unknown MCP server named `code-index`. |

### Attempt 2 Outcome

| Result | Status |
|---|---|
| Project analysis started | ⚠️ Not meaningfully |
| Initial plan created | ❌ No meaningful plan observed |
| Implementation started | ❌ No |
| Failure mode | Stuck on an unavailable / unknown MCP server: `code-index` |
| Manual intervention required | ✅ Yes |
| Attempt status | Failed |

## 6. Attempt 3 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:02` | 2 minutes | The model started familiarizing itself with the codebase. |
| `00:02+` | Shortly after 2 minutes | The model interrupted the task and returned an answer to the earlier `Hello` prompt instead of continuing with the actual implementation task. |

### Attempt 3 Outcome

| Result | Status |
|---|---|
| Project analysis started | ✅ Partially |
| Initial plan created | ❌ No meaningful plan observed |
| Implementation started | ❌ No |
| Failure mode | Lost task context and responded to the warm-up prompt |
| Manual intervention required | ✅ Yes |
| Attempt status | Failed |

## 7. Attempt 4 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:04` | 4 minutes | The model again got stuck trying to call the unknown MCP server `code-index`. |

### Attempt 4 Outcome

| Result | Status |
|---|---|
| Project analysis started | ⚠️ Not meaningfully |
| Initial plan created | ❌ No meaningful plan observed |
| Implementation started | ❌ No |
| Failure mode | Repeated failure on unavailable / unknown MCP server: `code-index` |
| Manual intervention required | ✅ Yes |
| Attempt status | Failed |

## 8. Implementation / Compilation Errors

No meaningful implementation phase was reached, so there were no useful compilation errors to evaluate.

| Area | Result |
|---|---|
| Code changes | No reliable implementation produced |
| Compilation | Not reached |
| Functional validation | Not reached |
| Feature testing | Not possible |

## 9. Final Outcome

The model failed to complete the benchmark task in all four attempts.

| Result | Status |
|---|---|
| Feature implementation started | ❌ No meaningful implementation |
| Feature compiles | ❌ Not reached |
| Feature works | ❌ Not reached |
| Manual intervention required | ✅ Yes |
| Main weak area | Tool-use stability, task persistence, and avoiding repetitive loops |
| Overall result | Failed |

## 10. Benchmark Observations

The `ornith:9b` model reacted quickly at the beginning of some attempts, especially when starting code analysis. However, speed did not translate into useful task completion.

The most important observations:

- The model began reading project files quickly in the first attempt.
- The first plan appeared after approximately `4 minutes`.
- The model frequently updated the plan, but the updates did not lead to implementation progress.
- In the first attempt, the model entered a repeated planning loop after around `15 minutes`.
- In the second and fourth attempts, the model got stuck trying to call an unknown MCP server named `code-index`.
- In the third attempt, the model appeared to lose the actual task context and responded to the earlier warm-up prompt `Hello`.
- No attempt produced a usable implementation.
- No attempt reached a reliable build or functional verification stage.

## 11. Assessment

| Category | Assessment |
|---|---|
| Initial responsiveness | Good — the model started reacting quickly. |
| Project discovery | Weak to partial — it started reading files, but did not reliably continue. |
| Planning behavior | Weak — frequent updates, but prone to repetition. |
| Tool-use stability | Very weak — repeated failure around unknown MCP server usage. |
| Task persistence | Very weak — one attempt reverted to answering the warm-up prompt. |
| Code implementation | Failed — no meaningful implementation was completed. |
| Build correctness | Not evaluated — implementation was not reached. |
| Runtime behavior | Not evaluated — feature was not produced. |
| Final usability | Not usable for this benchmark. |
| Overall result | Failed; the model was not stable enough for this Codex-based coding task. |

## 12. Comparison-Oriented Notes

Compared with a model that at least reaches implementation and compilation, this run failed much earlier in the workflow.

The main failure was not framework-specific coding accuracy. Instead, the blocking issues were:

| Failure Type | Impact |
|---|---|
| Repeated planning loop | Prevented progress from planning to implementation. |
| Unknown MCP server call | Blocked execution before useful project work could happen. |
| Lost task context | Caused the model to respond to the warm-up prompt instead of the real task. |
| Lack of implementation output | Prevented compilation, testing, and feature validation. |