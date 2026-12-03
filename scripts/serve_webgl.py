#!/usr/bin/env python3
"""
Local HTTP server for testing the CareerQuest Unity WebGL build with proper
WASM/JS MIME types and clean caching headers.
"""

from __future__ import annotations

import http.server
import mimetypes
import socketserver
import sys
from pathlib import Path

BUILD_DIR = Path(__file__).resolve().parent.parent / "Builds" / "WebGL"
PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 8080

mimetypes.add_type("application/wasm", ".wasm")
mimetypes.add_type("application/javascript", ".js")


class CareerQuestWebGLHandler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=str(BUILD_DIR), **kwargs)

    def end_headers(self):
        if self.path.endswith(".gz"):
            self.send_header("Content-Encoding", "gzip")
        elif self.path.endswith(".br"):
            self.send_header("Content-Encoding", "br")
        self.send_header("Cache-Control", "no-cache")
        super().end_headers()


def main() -> None:
    if not BUILD_DIR.exists():
        print(f"ERROR: WebGL build directory not found at {BUILD_DIR}. Build WebGL in Unity first.")
        sys.exit(1)

    with socketserver.TCPServer(("127.0.0.1", PORT), CareerQuestWebGLHandler) as httpd:
        print(f"Serving CareerQuest WebGL from {BUILD_DIR} at http://127.0.0.1:{PORT}/")
        try:
            httpd.serve_forever()
        except KeyboardInterrupt:
            print("\nServer stopped.")


if __name__ == "__main__":
    main()
