# Lion Rock Legends

A 2D top-down action-adventure starter project set in ancient Sri Lanka, built with **Godot 4.3+ (GDScript)** and a **Python FastAPI** backend backed by **Supabase (PostgreSQL)**.

## Locations

1. **Sigiriya Lion Rock** — Defend the Lion Gate against 4 raiders. Reward: `Sigiriya Fresco Fragment`.
2. **Sri Pada (Adam's Peak)** — Protect pilgrims on the night path against 3 bandits. Reward: `Sunrise Relic`.
3. **Ritigala Forest Monastery** — Clear 5 raiders from the ruins and defend the old reservoirs. Reward: `Ancient Bronze Seal`.

All conflicts are fictional and ancient-era. Location copy, enemy counts, and rewards live in `game/data/locations.json`.

## Project Structure

```text
lion-rock-legends/
├── game/
│   ├── project.godot
│   ├── autoload/
│   │   ├── game_state.gd
│   │   └── api_client.gd
│   ├── data/
│   │   └── locations.json
│   ├── scripts/
│   │   ├── player.gd
│   │   ├── enemy.gd
│   │   └── location.gd
│   └── scenes/
│       ├── raider.tscn
│       ├── sigiriya.tscn
│       ├── sri_pada.tscn
│       └── ritigala.tscn
├── backend/
│   ├── main.py
│   ├── config.py
│   ├── requirements.txt
│   ├── .env.example
│   ├── .gitignore
│   ├── schema.sql
│   └── tests/
│       └── test_api.py
├── .gitignore
└── README.md
```

## Supabase Schema Setup

1. Create a new Supabase project.
2. Open the **SQL Editor** in the Supabase dashboard.
3. Paste and run the contents of `backend/schema.sql`.
4. Copy your **Project URL** and **service_role** key from **Project Settings -> API** (keep the service role key strictly on the backend).

## Backend Setup (FastAPI)

```powershell
cd backend
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
copy .env.example .env
# Edit .env with your SUPABASE_URL and SUPABASE_SERVICE_KEY
uvicorn main:app --reload
```

The API runs at `http://127.0.0.1:8000` with interactive docs at `http://127.0.0.1:8000/docs`.

### Running Backend Tests

```powershell
cd backend
pytest
```

Tests mock the Supabase client and require no network access or `.env` file.

## Godot Client Setup

1. Open **Godot 4.3+**.
2. Click **Import** and select `game/project.godot`.
3. Press **F5** to run the main scene (`res://scenes/sigiriya.tscn`).
4. Controls:
   - Move: **WASD** or **Arrow Keys**
   - Attack: **Space**

Clearing all raiders in a location completes its quest, prints the earned reward to the Output console, and sends progress to `POST http://127.0.0.1:8000/progress`.

## Notes

- Never commit `.env` files or service role keys.
- CORS is currently open (`allow_origins=["*"]`) for local development and should be restricted before deployment.
