from typing import Literal

from fastapi import Depends, FastAPI, Header, HTTPException, Query
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field
from supabase import Client, create_client

from config import settings

LOCATIONS = {"sigiriya", "sri_pada", "ritigala"}
LocationId = Literal["sigiriya", "sri_pada", "ritigala"]

app = FastAPI(title="Lion Rock Legends API")

# TODO: Restrict allow_origins to trusted client origins before production deployment.
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

supabase: Client | None = None
if settings.supabase_url and settings.supabase_service_key:
    supabase = create_client(settings.supabase_url, settings.supabase_service_key)


class ProgressIn(BaseModel):
    player_name: str = Field(..., max_length=32)
    health: int = Field(..., ge=0, le=100)
    current_location: LocationId
    completed_quests: list[str] = Field(default_factory=list, max_length=100)
    inventory: list[str] = Field(default_factory=list, max_length=200)


class ScoreIn(BaseModel):
    score: int = Field(..., ge=0, le=1_000_000)


def get_supabase() -> Client:
    if supabase is None:
        raise HTTPException(status_code=503, detail="Supabase client is not configured.")
    return supabase


def get_player_id(
    x_player_id: str = Header(..., alias="X-Player-Id", min_length=8, max_length=64),
) -> str:
    return x_player_id


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/progress")
def save_progress(
    payload: ProgressIn,
    player_id: str = Depends(get_player_id),
    db: Client = Depends(get_supabase),
) -> dict:
    record = {
        "player_id": player_id,
        **payload.model_dump(),
    }
    response = db.table("progress").upsert(record, on_conflict="player_id").execute()
    return {"status": "saved", "data": response.data[0] if response.data else record}


@app.get("/progress")
def load_progress(
    player_id: str = Depends(get_player_id),
    db: Client = Depends(get_supabase),
) -> dict:
    response = (
        db.table("progress")
        .select("*")
        .eq("player_id", player_id)
        .limit(1)
        .execute()
    )
    if not response.data:
        raise HTTPException(status_code=404, detail="Progress not found.")
    return response.data[0]


@app.post("/scores")
def submit_score(
    payload: ScoreIn,
    player_id: str = Depends(get_player_id),
    db: Client = Depends(get_supabase),
) -> dict:
    record = {
        "player_id": player_id,
        "score": payload.score,
    }
    response = db.table("scores").insert(record).execute()
    return {"status": "submitted", "data": response.data[0] if response.data else record}


@app.get("/leaderboard")
def get_leaderboard(
    limit: int = Query(default=10, ge=1, le=50),
    db: Client = Depends(get_supabase),
) -> list[dict]:
    response = (
        db.table("scores")
        .select("id, player_id, score, created_at")
        .order("score", desc=True)
        .limit(limit)
        .execute()
    )
    return response.data or []
