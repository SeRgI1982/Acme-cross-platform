# Local LLM Benchmark Report — Ornith:35B

## 1. Benchmark Context

| Field | Value |
|---|---|
| Model under test | `ornith:35b` |
| Execution interface | Codex |
| Test scenario | Implementing the “Add Movie” feature |
| Main prompt source | `AddMoviePrompt.txt` |
| Warm-up prompt | `Hello` |
| Timestamp format | `HH:MM:SS` |
| Number of attempts | 6 attempts plus one new-session follow-up attempt |
| Final result | Partially successful — the feature required several follow-up fixes and small manual corrections |
| Goal of the benchmark | Evaluate how the local model behaves during a practical coding task: codebase discovery, planning, implementation, compilation fixes, UI correction, recovery after errors, and final feature usability. |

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

The purpose of this warm-up prompt was to fully load the model into VRAM before starting the real benchmark task.

The second prompt was the actual implementation prompt loaded from:

```text
AddMoviePrompt.txt
```

## 4. Test Attempts Overview

| Attempt | Result | Main Observation |
|---:|---|---|
| 1 | Partially failed | The model quickly analyzed the code, created a plan, generated files, and attempted to build the project, but produced several compilation errors. |
| 2 | Successful fix | Fixed `SqliteVideoRepository` missing `AddVideoAsync(Video)` in around 30–40 seconds. |
| 3 | Successful fix | Fixed `AddMovieDialogView` build issue in 2 minutes 27 seconds. |
| 4 | Successful fix with remaining quality concerns | Fixed broken / cut-off `AddMovieDialogView` content in 9 minutes 14 seconds. Required small manual changes afterwards. |
| 5 | Failed | Asked to add the missing “Add Movie” button; after 5 minutes, the model did nothing useful and stopped. |
| 6 | Failed | Same “Add Movie” button issue; after 5 seconds, the model did nothing useful and stopped. |
| New session | Partially failed | Attempted to add the missing button for 8 minutes, but the project did not build. Small manual corrections were required. |

## 5. Attempt 1 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:00:20` | 20 seconds | The model started familiarizing itself with the codebase immediately. |
| `00:05:00` | 5 minutes | Initial plan was created. |
| `00:05:30` | 5 minutes 30 seconds | First files were created based on the plan. |
| `00:14:20` | 14 minutes 20 seconds | First approval question: permission requested to remove `obj/bin` folders. |
| `00:15:00` | 15 minutes | Second approval question: permission requested to remove `obj/bin` folders. |
| `00:15:30` | 15 minutes 30 seconds | Another `obj/bin` removal question appeared while the model was building the projects. |
| `00:18:30` | 18 minutes 30 seconds | Plan update. |
| `00:20:25` | 20 minutes 25 seconds | End of the first attempt. |

### Attempt 1 Compilation Errors

| Area | Error |
|---|---|
| Missing namespace / project reference | The type or namespace name `Models` could not be found. Possible missing `using` directive or assembly reference. |
| Dialog service contract | `Dialog` does not implement interface member `IDialogService.ShowDialogWithInputAsync(AddMovieParameters)`. |
| Repository implementation | `SqliteVideoRepository` does not implement interface member `IVideoRepository.AddVideoAsync(Video)`. |
| Missing DTO | The type or namespace name `AddMovieRequestDto` could not be found. Possible missing `using` directive or assembly reference. |

### Attempt 1 Outcome

| Result | Status |
|---|---|
| Project analysis started | ✅ Yes |
| Initial plan created | ✅ Yes |
| Files created | ✅ Yes |
| Project build attempted | ✅ Yes |
| Feature compiled | ❌ No |
| Feature worked | ❌ No |
| Main failure mode | Incomplete integration and missing / mismatched types |
| Attempt status | Partially failed |

## 6. Attempt 2 — Fix `SqliteVideoRepository`

The second attempt focused on the following error:

```text
'SqliteVideoRepository' does not implement interface member 'IVideoRepository.AddVideoAsync(Video)'
```

| Metric | Result |
|---|---|
| Fix time | Around 30–40 seconds |
| Result | Fixed |
| Difficulty level | Simple implementation / interface mismatch |
| Model behavior | Fast and effective |

### Attempt 2 Outcome

| Result | Status |
|---|---|
| Error understood | ✅ Yes |
| Fix applied | ✅ Yes |
| Manual intervention required | ❌ Not meaningfully |
| Attempt status | Successful fix |

## 7. Attempt 3 — Fix `AddMovieDialogView` Build Issue

The third attempt addressed a build problem in `AddMovieDialogView`.

| Metric | Result |
|---|---|
| Issue | `AddMovieDialogView` did not build |
| Fix time | 2 minutes 27 seconds |
| Result | Fixed |
| Model behavior | Effective on a focused UI/build issue |

### Attempt 3 Outcome

| Result | Status |
|---|---|
| Error understood | ✅ Yes |
| Fix applied | ✅ Yes |
| Build issue resolved | ✅ Yes |
| Attempt status | Successful fix |

## 8. Attempt 4 — Fix Broken `AddMovieDialogView` Content

The fourth attempt was required because `AddMovieDialogView` still did not work correctly and some content appeared to be cut off.

| Metric | Result |
|---|---|
| Issue | `AddMovieDialogView` still did not work correctly and had missing / cut-off content |
| Fix time | 9 minutes 14 seconds |
| Result | Mostly fixed |
| Manual changes required | Yes, small manual corrections were still needed |
| Model behavior | Slower, but continued working toward a usable result |

### Attempt 4 Outcome

| Result | Status |
|---|---|
| UI issue understood | ✅ Mostly |
| Fix applied | ✅ Yes |
| Fully correct output | ⚠️ Not fully |
| Manual intervention required | ✅ Yes, small changes |
| Attempt status | Successful enough, but not fully autonomous |

## 9. Attempt 5 — Missing “Add Movie” Button

The fifth attempt focused on a missing UI entry point:

```text
Missing "Add Movie" button
```

| Metric | Result |
|---|---|
| Time spent | Around 5 minutes |
| Result | No useful change |
| Model behavior | Did not make progress and stopped |
| Attempt status | Failed |

### Attempt 5 Outcome

| Result | Status |
|---|---|
| Issue understood | ❌ Not effectively |
| Fix applied | ❌ No |
| Project updated | ❌ No meaningful change |
| Attempt status | Failed |

## 10. Attempt 6 — Missing “Add Movie” Button

The sixth attempt repeated the same request:

```text
Missing "Add Movie" button
```

| Metric | Result |
|---|---|
| Time spent | Around 5 seconds |
| Result | No useful change |
| Model behavior | Stopped almost immediately |
| Attempt status | Failed |

### Attempt 6 Outcome

| Result | Status |
|---|---|
| Issue understood | ❌ No |
| Fix applied | ❌ No |
| Project updated | ❌ No |
| Attempt status | Failed |

## 11. New Session — Add Missing Button

A new session was started to attempt adding the missing “Add Movie” button.

| Metric | Result |
|---|---|
| Time spent | Around 8 minutes |
| Result | Project did not build |
| Manual changes required | Yes, small manual corrections |
| Attempt status | Partially failed |

### New Session Outcome

| Result | Status |
|---|---|
| Work attempted | ✅ Yes |
| Button-related changes attempted | ✅ Yes |
| Project compiled | ❌ No |
| Manual intervention required | ✅ Yes |
| Attempt status | Partially failed |

## 12. Final Outcome

The model did not complete the full feature autonomously, but it performed noticeably better than weaker local models in this benchmark.

| Result | Status |
|---|---|
| Feature implementation started | ✅ Yes |
| Files created | ✅ Yes |
| Build attempted | ✅ Yes |
| Simple errors fixed | ✅ Yes |
| UI issues fixed | ⚠️ Partially |
| Missing button issue resolved autonomously | ❌ No |
| Feature compiles | ⚠️ Only after manual corrections |
| Feature works | ⚠️ Requires manual corrections |
| Manual intervention required | ✅ Yes |
| Main weak area | Final UI integration, missing entry-point wiring, and avoiding incomplete fixes |
| Overall result | Partially successful and promising for a local model |

## 13. Benchmark Observations

The `ornith:35b` model showed strong initial responsiveness and was able to move from codebase analysis to planning and file generation quickly. Compared with smaller or less stable models, it was much more willing to take action and modify the project.

The most important observations:

- The model started inspecting the codebase after only `20 seconds`.
- It created an initial plan in around `5 minutes`.
- It began creating files shortly after the plan, at around `5 minutes 30 seconds`.
- The first full attempt ended after `20 minutes 25 seconds`.
- The first implementation produced several compilation errors, mostly related to missing types, incomplete interface implementations, and integration mismatches.
- The model handled simple focused fixes well.
- The `SqliteVideoRepository.AddVideoAsync(Video)` issue was fixed in around 30–40 seconds.
- The `AddMovieDialogView` build issue was fixed in 2 minutes 27 seconds.
- A more complex UI correction took 9 minutes 14 seconds and still required small manual changes.
- The model struggled with adding the missing “Add Movie” button.
- Two follow-up attempts to add the button failed.
- A new session attempted the button fix for around 8 minutes, but the project still did not build.
- Despite the issues, the model was fast, proactive, and capable of fixing simple errors.

## 14. Assessment

| Category | Assessment |
|---|---|
| Initial responsiveness | Very good — the model started code analysis almost immediately. |
| Project discovery | Good — it quickly began reading and understanding the codebase. |
| Planning behavior | Good — it produced a plan within 5 minutes and updated it later. |
| Tool-use / file modification behavior | Good — it created files and attempted to build the project. |
| Task persistence | Mixed — strong during the first attempt, weaker during later UI/button fixes. |
| Code implementation | Partial — meaningful implementation was started, but not completed correctly. |
| Framework / project integration accuracy | Mixed — several missing type and interface integration issues appeared. |
| Build correctness | Initially failed, then partially improved through follow-up fixes. |
| Simple error recovery | Good — simple compile errors were fixed quickly. |
| UI implementation accuracy | Weak to mixed — `AddMovieDialogView` required multiple fixes and manual cleanup. |
| Final usability | Requires manual correction. |
| Overall result | Promising for a local model, especially in speed and simple fix handling, but not fully autonomous for this task. |

## 15. Comparison-Oriented Notes

This run is significantly better than models that fail before implementation, loop on plans, or only generate code in the chat window. `ornith:35b` reached actual project modification and attempted compilation, which makes it more practically useful in a Codex-style workflow.

However, it still struggled with end-to-end feature completion.

| Strength | Evidence |
|---|---|
| Fast startup | Began reading code after around 20 seconds. |
| Quick planning | Created a plan after around 5 minutes. |
| Fast implementation start | Began creating files around 30 seconds after the plan. |
| Simple fix capability | Fixed repository interface issue in around 30–40 seconds. |
| Focused build fix capability | Fixed `AddMovieDialogView` build issue in 2 minutes 27 seconds. |

| Weakness | Impact |
|---|---|
| Incomplete first implementation | Produced multiple compilation errors. |
| Missing type / namespace handling | Generated references to missing or incorrectly placed types. |
| UI lifecycle and layout issues | Required several follow-up fixes and manual cleanup. |
| Missing button wiring | Could not reliably add the final UI entry point. |
| Inconsistent follow-up performance | Later attempts stopped early or failed to produce buildable code. |

## 16. Final Notes

The overall result is positive for a local model. There were several small errors and the final implementation still required manual correction, but the model was fast, proactive, and capable of handling simple focused fixes.

The strongest takeaway is that `ornith:35b` is usable as an assisted local coding model for iterative development, especially when the developer actively reviews the output and guides focused fixes.

It is not yet reliable enough to complete this feature fully autonomously, but it is noticeably more useful than models that fail during planning, tool usage, or basic project navigation.