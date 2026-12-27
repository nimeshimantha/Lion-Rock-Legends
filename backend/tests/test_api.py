from types import SimpleNamespace
from unittest.mock import MagicMock

import pytest
from fastapi.testclient import TestClient

import main


@pytest.fixture
def mock_supabase(monkeypatch: pytest.MonkeyPatch) -> MagicMock:
    client = MagicMock()
    table = MagicMock()
    client.table.return_value = table

    table.upsert.return_value.execute.return_value = SimpleNamespace(data=[{"player_id": "player-1234"}])
    table.insert.return_value.execute.return_value = SimpleNamespace(data=[{"player_id": "player-1234", "score": 500}])
    table.select.return_value.eq.return_value.limit.return_value.execute.return_value = SimpleNamespace(data=[])
    table.select.return_value.order.return_value.limit.return_value.execute.return_value = SimpleNamespace(data=[])

    monkeypatch.setattr(main, "supabase", client)
    return client


@pytest.fixture
def client(mock_supabase: MagicMock) -> TestClient:
    return TestClient(main.app)


def test_health_returns_ok(client: TestClient) -> None:
    response = client.get("/health")
    assert response.status_code == 200
    assert response.json() == {"status": "ok"}


def test_post_progress_rejects_health_above_100(client: TestClient) -> None:
    response = client.post(
        "/progress",
        headers={"X-Player-Id": "player-1234"},
        json={
            "player_name": "Kassapa",
            "health": 101,
            "current_location": "sigiriya",
            "completed_quests": [],
            "inventory": [],
        },
    )
    assert response.status_code == 422


def test_post_scores_rejects_score_above_limit(client: TestClient) -> None:
    response = client.post(
        "/scores",
        headers={"X-Player-Id": "player-1234"},
        json={"score": 1_000_001},
    )
    assert response.status_code == 422


def test_missing_player_id_header_returns_422(client: TestClient) -> None:
    response = client.post(
        "/progress",
        json={
            "player_name": "Kassapa",
            "health": 100,
            "current_location": "sigiriya",
            "completed_quests": [],
            "inventory": [],
        },
    )
    assert response.status_code == 422
