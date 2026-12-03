from __future__ import annotations

import time
from collections import defaultdict, deque
from typing import Deque, Dict

from fastapi import HTTPException, Request


class SlidingWindowRateLimiter:
    """Lightweight in-memory per-client rate limiter for the prototype backend."""

    def __init__(self, max_requests_per_minute: int) -> None:
        self.max_requests = max_requests_per_minute
        self._buckets: Dict[str, Deque[float]] = defaultdict(deque)

    def check(self, request: Request) -> None:
        now = time.monotonic()
        client_host = request.client.host if request.client else "unknown"
        session_hdr = request.headers.get("X-Session-Id", "")
        key = f"{client_host}:{session_hdr}" if session_hdr else client_host

        bucket = self._buckets[key]
        cutoff = now - 60.0
        while bucket and bucket[0] < cutoff:
            bucket.popleft()

        if len(bucket) >= self.max_requests:
            raise HTTPException(
                status_code=429,
                detail="Too many requests. Please wait a moment before trying again.",
            )
        bucket.append(now)

    def reset(self) -> None:
        self._buckets.clear()
