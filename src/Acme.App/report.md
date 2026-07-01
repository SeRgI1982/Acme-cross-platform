# Local LLM Benchmark Report — Gemma4:12B

## 1. Benchmark Context

| Field | Value |
|---|---|
| Model under test | `gemma4:12b` |
| Execution interface | Codex |
| Test scenario | Implementing the “Add Movie” feature |
| Main prompt source | `AddMoviePrompt.txt` |
| Warm-up prompt | `Hello` |
| Timestamp format | `HH:MM:SS` where available |
| Number of attempts | 3 |
| Final result | Failed — the model did not produce a complete or usable implementation |
| Goal of the benchmark | Evaluate how the local model behaves during a practical coding task: understanding the prompt, modifying the correct project files, producing coherent implementation changes, and responding to clarification. |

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

| Attempt | Prompt / Action | Result | Main Failure Mode |
|---:|---|---|---|
| 1 | Main prompt from `AddMoviePrompt.txt` | Failed | The model quickly proposed changes and then stopped without implementing the feature. |
| 2 | Follow-up prompt: `Implement` | Failed | The model created four files in seemingly random locations and stopped after roughly 1.5 minutes. |
| 3 | Clarification attempt | Failed | The model insisted that the four generated files represented the complete functionality, despite guidance that more work was needed. |

## 5. Attempt 1 Timeline

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:01:20` | 1 minute 20 seconds | The model very quickly proposed changes and then ended the run. |

### Attempt 1 Outcome

| Result | Status |
|---|---|
| Project analysis started | ⚠️ Minimal |
| Implementation started | ❌ No meaningful implementation |
| Files changed | ❌ No meaningful project changes observed |
| Feature completed | ❌ No |
| Failure mode | Premature completion after proposing changes |
| Attempt status | Failed |

## 6. Attempt 2 Timeline

The second attempt used a short follow-up instruction:

```text
Implement
```

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| `00:00` | Start of attempt | From the first minute, the model started creating files. |
| `~00:01:30` | Around 1 minute 30 seconds | The model finished after creating four files in seemingly random locations. |

### Files / Areas Created

The generated files were related to the following areas:

| Area | Observation |
|---|---|
| DTO | A DTO file was created. |
| Controller | A controller file was created. |
| Dialog service interface | An interface for a dialog service was created. |
| Additional file | A fourth file was created, but the overall placement and integration appeared random rather than aligned with the existing architecture. |

### Attempt 2 Outcome

| Result | Status |
|---|---|
| Project analysis started | ⚠️ Insufficient |
| Implementation started | ✅ Superficially |
| Files changed | ✅ Yes, four files |
| Files placed correctly | ❌ No — locations appeared random |
| Integration with existing codebase | ❌ No meaningful integration observed |
| Feature completed | ❌ No |
| Failure mode | Fast but shallow file generation without correct architectural integration |
| Attempt status | Failed |

## 7. Attempt 3 Timeline

The third attempt was a clarification attempt intended to steer the model toward the actual missing implementation.

| Timestamp | Elapsed Time | Event |
|---:|---:|---|
| N/A | N/A | The model resisted the clarification and continued to claim that the four previously generated files represented the complete functionality. |
| N/A | N/A | Instead of applying changes to physical project files, the model generated code in the chat window. |

### Attempt 3 Outcome

| Result | Status |
|---|---|
| Responded to clarification | ⚠️ Yes, but incorrectly |
| Accepted that implementation was incomplete | ❌ No |
| Modified physical files | ❌ No |
| Generated code in chat only | ✅ Yes |
| Feature completed | ❌ No |
| Failure mode | Incorrect self-assessment and failure to apply changes to the project |
| Attempt status | Failed |

## 8. Implementation / Compilation Errors

The model did not reach a reliable implementation stage, so compilation quality could not be meaningfully evaluated.

| Area | Result |
|---|---|
| Code changes | Partial and incorrectly placed |
| Compilation | Not meaningfully evaluated |
| Functional validation | Not reached |
| Feature testing | Not possible |
| Architecture alignment | Failed |

## 9. Final Outcome

The model failed to complete the benchmark task across all three attempts.

| Result | Status |
|---|---|
| Feature implementation started | ⚠️ Superficially in attempt 2 |
| Feature compiles | ❌ Not reached / not meaningfully evaluated |
| Feature works | ❌ No |
| Manual intervention required | ✅ Yes |
| Main weak area | Project understanding, file placement, architectural integration, and task completion |
| Overall result | Failed |

## 10. Benchmark Observations

The `gemma4:12b` model was fast, but the output quality was not sufficient for this Codex-based coding task.

The most important observations:

- The model responded very quickly.
- In the first attempt, it proposed changes and ended after approximately `1 minute 20 seconds`.
- In the second attempt, it started creating files almost immediately.
- The second attempt ended after roughly `1 minute 30 seconds`.
- Four files were created, but they appeared to be placed in random or poorly integrated locations.
- The generated artifacts did not represent a complete “Add Movie” feature.
- During the clarification attempt, the model insisted that the four files were sufficient.
- The model generated code in the chat window instead of applying changes to the physical project files.
- The main issue was not speed, but lack of project understanding and inability to integrate the feature into the existing codebase.

## 11. Assessment

| Category | Assessment |
|---|---|
| Initial responsiveness | Very good — the model responded quickly. |
| Project discovery | Very weak — it did not sufficiently understand the existing project structure. |
| Planning behavior | Weak — changes were proposed quickly, but without a reliable implementation path. |
| Tool-use / file modification behavior | Weak — files were created, but not correctly integrated. |
| Task persistence | Weak — clarification did not correct the implementation direction. |
| Code implementation | Failed — only superficial and poorly placed files were produced. |
| Architecture alignment | Very weak — generated files did not fit the existing solution structure. |
| Build correctness | Not meaningfully evaluated. |
| Runtime behavior | Not evaluated — the feature was not completed. |
| Final usability | Not usable for this benchmark. |
| Overall result | Failed; the model was fast but not reliable enough for this coding task. |

## 12. Comparison-Oriented Notes

This run failed differently from models that get stuck in long planning loops. `gemma4:12b` did not spend much time planning or looping. Instead, it moved quickly but produced shallow, incomplete, and poorly integrated output.

| Failure Type | Impact |
|---|---|
| Premature completion | The model stopped before producing an actual implementation. |
| Random file placement | Created files did not appear to fit the existing project architecture. |
| Superficial implementation | Generated files did not represent a complete feature. |
| Incorrect self-assessment | The model insisted the implementation was complete despite clarification. |
| Chat-only code generation | Later code was shown in the chat window instead of being applied to physical files. |
