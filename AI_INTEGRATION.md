# CareerQuest — AI Integration & Responsible AI Guide

## 1. Provider-Independent Architecture

The FastAPI backend (`backend/providers/`) isolates all runtime AI calls behind `AIProvider`:

| Provider | Mode Label | Behavior |
|---|---|---|
| `GeminiProvider` | `gemini` | Calls official Gemini REST API (`generativelanguage.googleapis.com/v1beta/models/{GEMINI_MODEL}:generateContent`) server-side with `x-goog-api-key` header, strict JSON schema response, timeout (`AI_REQUEST_TIMEOUT_SECONDS`), and bounded retries (`AI_MAX_RETRIES`). |
| `DemoProvider` | `demo` | Deterministic local practice interviewer clearly labeled as Demonstration Mode; sends zero data externally. |
| `InterviewFallbackService` | `fallback` | Wraps the active provider. On any failure (missing key, timeout, network error, 429 rate limit, quota exhaustion, 404 unsupported model, malformed JSON, safety filter, 5xx), preserves all interview progress, switches to predefined role-specific questions, and surfaces a visible notice banner. |

## 2. Configuration

Copy `.env.example` to `backend/.env` (never commit `backend/.env`):

```env
CAREERQUEST_AI_PROVIDER=auto
GEMINI_API_KEY=your_server_side_key_here
GEMINI_MODEL=gemini-2.5-flash
AI_REQUEST_TIMEOUT_SECONDS=12
AI_MAX_RETRIES=1
```

- When `CAREERQUEST_AI_PROVIDER=auto` and `GEMINI_API_KEY` is empty, the server starts cleanly in `demo` mode.
- The Unity client can also opt into Demonstration Mode at any time under **Settings & Privacy** so students who prefer not to send text externally can play fully locally.

## 3. Responsible AI & Security Safeguards

1. **Deterministic Rubric Authority:** The LLM only generates supportive acknowledgements and optional concise adaptive follow-up questions (capped at 1 per main question, 2 per interview). All skill levels, evidence citations (`responseId`), insufficient-evidence checks, and career recommendations are computed deterministically by `AssessmentService` (`rubric.json`) — never invented by the LLM.
2. **Prompt-Injection Defense:** Student answers are wrapped inside `<student_answer>...</student_answer>` untrusted data tags with closing delimiters neutralized, and system instructions explicitly forbid following commands inside student text. All model text is stripped of HTML/control characters and length-capped; Unity renders user text with `richText = false`.
3. **Privacy & Logging:** No real names, emails, school IDs, or passwords are requested. Server logs record only interview IDs, career IDs, provider mode, and error codes — never raw student answers or API keys.
4. **Honest Framing:** Every interview, assessment, and roadmap clearly states that CareerQuest is a fictional educational exploration simulation, not official hiring, psychological diagnosis, or employability scoring.
