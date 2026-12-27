-- Lion Rock Legends Supabase Schema
-- Note: The FastAPI backend connects using the Supabase service role key,
-- which bypasses Row Level Security (RLS). RLS is enabled on both tables so
-- direct anonymous/public access is blocked by default.

create table if not exists public.progress (
    player_id text primary key,
    player_name text not null,
    health integer not null check (health >= 0 and health <= 100),
    current_location text not null,
    completed_quests text[] not null default '{}',
    inventory text[] not null default '{}',
    updated_at timestamptz not null default now()
);

create table if not exists public.scores (
    id bigint generated always as identity primary key,
    player_id text not null,
    score integer not null check (score >= 0 and score <= 1000000),
    created_at timestamptz not null default now()
);

create index if not exists idx_scores_score_desc on public.scores (score desc);

alter table public.progress enable row level security;
alter table public.scores enable row level security;
