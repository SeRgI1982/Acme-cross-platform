# Local LLM Benchmark Summary — Add Movie Feature

## 1. Scope

This summary compares the local LLM models tested with the same practical coding scenario:

| Field | Value |
|---|---|
| Scenario | Implementing the “Add Movie” feature |
| Main prompt | `AddMoviePrompt.txt` |
| Execution interface | Codex |
| Warm-up prompt | `Hello` |
| Goal | Evaluate practical coding usefulness: codebase discovery, implementation, build correctness, fix capability, UI integration, and autonomy. |

## 2. Test Environment

| Component | Specification |
|---|---|
| CPU | Intel Core i7-3770K |
| RAM | 32 GB DDR3 |
| GPU | NVIDIA GeForce RTX 3090 |
| VRAM | 24 GB |
| Storage | Samsung SSD 870 EVO 1TB |
| OS | Windows 10 Pro 64-bit, 22H2, build 19045.7417 |

Additional runtime detail explicitly noted for one run:

| Model | Runtime Detail |
|---|---|
| `qwen3.6:35B` | Run in Codex through Ollama `0.31.1` |

## 3. Condensed Results

| Model | Approx. Runtime / Attempts | Reached Implementation? | Build / Fix Capability | Final Result | Overall Assessment |
|---|---:|---|---|---|---|
| `ornith:35b` | First attempt: `00:20:25`; multiple follow-up fixes | ✅ Yes | ✅ Good for simple/focused fixes | ⚠️ Partial success, manual corrections needed | Best practical result |
| `qwen3.6:35B` | `02:47` | ✅ Yes | ⚠️ Several manual/API fixes needed | ⚠️ Worked after manual correction | Capable but very slow |
| `gemma4:12b` | ~1–2 minutes per attempt | ⚠️ Superficially | ❌ Poor integration | ❌ Failed | Fast but too shallow |
| `ornith:9b` | 4 failed attempts | ❌ No meaningful implementation | ❌ Not reached | ❌ Failed | Unstable in Codex workflow |

## 4. Ranking

| Rank | Model | Reason |
|---:|---|---|
| 1 | `ornith:35b` | Fast startup, real project modifications, build attempts, and good handling of simple follow-up fixes. |
| 2 | `qwen3.6:35B` | Reached a working feature after fixes, but the run was much slower and produced several WinUI/API errors. |
| 3 | `gemma4:12b` | Very fast, but produced shallow, poorly integrated changes and resisted correction. |
| 4 | `ornith:9b` | Failed before meaningful implementation due to planning loops, lost context, and invalid tool/server usage. |

## 5. Model-by-Model Summary

### `ornith:35b`

Best overall performer.

Strengths:

- Started analyzing the codebase almost immediately.
- Created a plan in around 5 minutes.
- Began creating files shortly after the plan.
- Reached real project modification and build attempts.
- Fixed simple errors quickly, including repository/interface mismatch.
- Handled focused build fixes reasonably well.

Weaknesses:

- Initial implementation still produced compilation errors.
- UI integration required multiple attempts.
- Could not reliably add the missing “Add Movie” button.
- Final result still required small manual corrections.

Verdict:

> Most useful model in this benchmark. Not fully autonomous, but practical as an assisted local coding model.

---

### `qwen3.6:35B`

Capable but slow.

Strengths:

- Reached implementation.
- Produced a plausible structure.
- Final feature worked after manual correction.

Weaknesses:

- Total run took around 2 hours 47 minutes.
- Generated several API/framework-level errors.
- WinUI-specific accuracy was weak.
- Required manual intervention for validation and `ContentDialog` behavior.

Verdict:

> Technically capable, but too slow for efficient iterative development in this setup.

---

### `gemma4:12b`

Fast but incomplete.

Strengths:

- Very quick response time.
- Started creating files almost immediately in the second attempt.

Weaknesses:

- Created only a few files in seemingly random places.
- Did not integrate the feature into the existing architecture.
- Claimed the incomplete output was sufficient.
- Generated code in chat instead of modifying physical files during clarification.

Verdict:

> Good speed, poor practical usefulness for this Codex-based coding workflow.

---

### `ornith:9b`

Unstable and not usable for this task.

Strengths:

- Initially reacted quickly.
- Started reading project files in one attempt.

Weaknesses:

- Entered repeated planning loops.
- Got stuck trying to use an unknown MCP server: `code-index`.
- Lost task context and answered the earlier warm-up prompt.
- Never reached meaningful implementation.

Verdict:

> Not reliable enough for this benchmark scenario.

## 6. Key Observations

| Observation | Details |
|---|---|
| Bigger local models performed better | `ornith:35b` and `qwen3.6:35B` reached actual implementation. |
| Speed alone was not enough | `gemma4:12b` was fast, but output quality was poor. |
| Tool-use stability mattered a lot | `ornith:9b` failed mainly because of loops and invalid tool/server behavior. |
| UI integration was the hardest part | Even the better models struggled with WinUI dialog/view/button wiring. |
| Focused fix prompts worked better than broad prompts | `ornith:35b` handled narrow follow-up errors much better than full feature completion. |
| Manual review remains required | No model completed the feature fully autonomously. |

## 7. Practical Recommendation

For this specific local Codex workflow:

| Use Case | Recommended Model |
|---|---|
| Best local coding assistant candidate | `ornith:35b` |
| Slow but capable fallback | `qwen3.6:35B` |
| Quick experiments / rough scaffolding only | `gemma4:12b` |
| Not recommended for this workflow | `ornith:9b` |

## 8. Final Conclusion

The best result came from `ornith:35b`. It was fast, proactive, and capable of real project modification. It still required manual corrections, especially around UI integration, but it showed the best balance between speed and practical usefulness.

`qwen3.6:35B` also reached a working result, but its execution time was too long for comfortable iteration.

`gemma4:12b` and `ornith:9b` were not reliable enough for this benchmark. `gemma4:12b` was fast but shallow, while `ornith:9b` was unstable and failed before implementation.

Overall recommendation:

> Continue benchmarking with `ornith:35b` as the primary local model, especially using short, focused follow-up prompts after each build error.
