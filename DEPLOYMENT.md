# CareerQuest — Build & Deployment Guide

## 1. Prerequisites
- **Unity:** Unity 6 LTS (`6000.3.30f1`) with **Web Build Support** (`webgl`) module and an active Unity license.
- **Python:** Python 3.11+ for the FastAPI AI backend.
- **Browser:** Current Chrome, Edge, or Firefox with WebAssembly & WebGL2 support.

## 2. Backend Setup & Launch

```powershell
cd backend
python -m venv .venv
.\.venv\Scripts\pip install -r requirements.txt
Copy-Item ..\.env.example .env
# Optional: edit backend\.env to add GEMINI_API_KEY for Live AI mode.
# Leave GEMINI_API_KEY empty to run in Demonstration Mode.
.\.venv\Scripts\uvicorn app.main:app --host 127.0.0.1 --port 8000
```

Verify health: `GET http://127.0.0.1:8000/api/v1/health`.

## 3. Unity Project Build & Automated Tests

After installing Unity 6.3 LTS + WebGL (via `scripts/finish_unity_setup.ps1`):

```powershell
# Run full batch-mode asset import, scene build, EditMode + PlayMode tests, and WebGL build:
powershell -ExecutionPolicy Bypass -File scripts\run_unity_build_and_tests.ps1
```

Or open the repository folder in Unity Editor and select:
- `CareerQuest -> 1. Build Entire Project (Assets + Scenes + Build Settings)`
- `CareerQuest -> 2. Build WebGL Release`

## 4. Serving the WebGL Build Locally

```powershell
python scripts\serve_webgl.py 8080
```

Then open `http://127.0.0.1:8080/` in your browser.

## 5. Production Web Hosting Notes
- Serve both the static WebGL build and the FastAPI backend over **HTTPS**.
- Configure `CORS_ALLOWED_ORIGINS` in `backend/.env` to match your exact frontend origin.
- Ensure your web server sends `application/wasm` for `.wasm` files (and `Content-Encoding: gzip` / `br` if switching Unity WebGL compression from `Disabled` to `Gzip`/`Brotli`).
- Never place `GEMINI_API_KEY` in Unity assets, WebGL templates, or client-side JavaScript.
