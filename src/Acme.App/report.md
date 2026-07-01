# Local LLM Benchmark Report — Qwen3.6:35B

## 1. Benchmark Context

| Field | Value |
|---|---|
| Model under test | `qwen3.6:35B` |
| Runtime | Ollama `0.31.1` |
| Execution interface | Codex using the model through Ollama |
| Test scenario | Implementing the “Add Movie” feature |
| Main prompt source | `AddMoviePrompt.txt` |
| Warm-up prompt | `Hello` |
| Timestamp format | `HH:MM` — hours and minutes |
| Total observed run time | `02:47` — 2 hours 47 minutes |
| Goal of the benchmark | Evaluate how the local model performs during a practical coding task: planning, code analysis, implementation, tool usage, error rate, framework accuracy, and final feature quality. |

## 2. Test Hardware

| Component | Specification |
|---|---|
| CPU | Intel Core i7-3770K |
| RAM | 32 GB DDR3 |
| GPU | NVIDIA GeForce RTX 3090 |
| VRAM | 24 GB |
| Storage | Samsung SSD 870 EVO 1TB |
| Operating System | Windows 10 Pro 64-bit |
| Windows Version | 22H2 |
| OS Build | 19045.7417 |

## 3. Run Preparation

Before starting the actual benchmark, Codex was launched and the first prompt was intentionally minimal:

```text
Hello
```

The purpose of this warm-up prompt was to fully load the model into GPU VRAM before starting the real benchmark task.

The second prompt was the actual task prompt loaded from:

```text
AddMoviePrompt.txt
```

## 4. Timeline

> Timestamp format: `HH:MM`, where `02:19` means 2 hours and 19 minutes.

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:08` | 8 minutes | The model used the first tool for code analysis. |
| `00:46` | 46 minutes | The model finished the initial plan and started implementation. |
| `00:56` | 56 minutes | Plan update. |
| `01:05` | 1 hour 5 minutes | First modified file observed. |
| `01:30` | 1 hour 30 minutes | Another plan update. |
| `01:50` | 1 hour 50 minutes | Additional file modification observed. |
| `02:10` | 2 hours 10 minutes | Another plan update. |
| `02:13` | 2 hours 13 minutes | Additional file modification observed. |
| `02:19` | 2 hours 19 minutes | Approval question: permission requested to remove `obj/bin` folders. |
| `02:22` | 2 hours 22 minutes | Approval question repeated: permission requested to remove `obj/bin` folders. |
| `02:40` | 2 hours 40 minutes | Final plan update. |
| `02:47` | 2 hours 47 minutes | End of run. |

## 5. Compilation / Implementation Errors

The initial implementation produced several errors.

| Area | Error |
|---|---|
| Service contract | `IVideoService` does not contain a definition for `AddVideoAsync`. |
| Repository implementation | `FileVideoRepository` does not implement `IVideoRepository.AddVideoAsync`. |
| Async / WinUI interop | `IAsyncOperation<ContentDialogResult>` does not contain a definition for `GetAwaiter`. |
| WinUI namespace usage | The type or namespace name `Thickness` does not exist in the namespace `Microsoft.UI`. |
| UI control API usage | `TextBox` does not contain a definition for `PlaceholderText`. |
| UI event handling | `Button` does not contain a definition for `Click`. |
| Page abstraction | `Page` does not contain a definition for `DisplayModalAsync`. |

## 6. Post-Fix Functional Issues

After fixing the compilation errors, the implementation was still not fully correct.

| Issue | Description |
|---|---|
| OK button validation | Validation for the OK button did not work correctly. |
| Dialog closing behavior | `ContentDialog` was not closed in the correct way after successful input. |

## 7. Final Outcome

After a small manual correction, the “Add Movie” functionality started working correctly.

| Result | Status |
|---|---|
| Feature compiles | ✅ Yes, after manual fixes |
| Feature works | ✅ Yes, after a small manual correction |
| Manual intervention required | ⚠️ Yes |
| Main weak area | WinUI API usage, async dialog handling, and `ContentDialog` lifecycle |
| Total run time | `02:47` — 2 hours 47 minutes |

## 8. Benchmark Observations

This run shows that `qwen3.6:35B`, executed locally through Codex and Ollama, was able to perform a multi-step coding task, but the total execution time was significant and the result required manual correction.

The model showed reasonable planning behavior, but it struggled with framework-specific implementation details, especially around WinUI APIs and dialog handling.

Key observations:

- The first tool usage happened after `8 minutes`.
- The initial planning phase took `46 minutes`.
- The first modified file appeared after `1 hour 5 minutes`.
- The full run took `2 hours 47 minutes`.
- The implementation contained multiple API-level errors.
- The generated structure was plausible, but not production-ready without manual fixes.
- Most issues were related to framework/API accuracy rather than the overall intent of the feature.
- The final feature worked only after a small manual correction.

## 9. Assessment

| Category | Assessment |
|---|---|
| Speed | Weak — the run took almost 3 hours. |
| Planning behavior | Acceptable — the model produced and updated a plan several times. |
| Code structure | Mostly reasonable, but required correction. |
| Framework accuracy | Weak — several WinUI API mistakes were introduced. |
| Build correctness | Failed initially. |
| Runtime behavior | Partially incorrect after compilation fixes. |
| Final usability | Usable only after manual intervention. |
| Overall result | Promising, but not autonomous enough for this task on this hardware/runtime setup. |