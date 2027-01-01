# METRO LIFE

**Your Life. Your City. Your Story.**

METRO LIFE is an Android online multiplayer city role-play game built with **Unity and C#**.

## Project status

The repository is initialized. The game client, backend deployment, multiplayer server, and Android build are not implemented yet.

## Planned first release

- Email registration and login
- Google sign-in
- Player profiles and clay-style characters
- One initial city map
- Multiplayer sessions and player synchronization
- Public chat and player reports
- Vehicles and basic driving
- Jobs and missions
- Server-authoritative COIN and GEM wallets
- Web administration panel with moderation tools

## Technology direction

- Game client: Unity (3D, URP, C#)
- Identity and database: Supabase Auth + PostgreSQL
- Realtime: evaluated separately for chat and authoritative gameplay
- Game server: dedicated, server-authoritative process
- Admin: web dashboard backed by protected server APIs

## Repository layout

- `Unity/` — Unity client source and project documentation
- `Backend/` — trusted server-side API and services
- `Database/` — database migrations and policies
- `Admin-Panel/` — moderation dashboard
- `Documentation/` — architecture, milestones, and decisions

## Security principles

- Never put service-role keys, private API keys, or server secrets in the Unity client.
- The client must not decide wallet balances, ban status, or authoritative player state.
- All economy changes must be validated by trusted server code and recorded.
- Moderation actions must be permission-checked and audited.
- Chat should support reporting, blocking, and moderation.

## Development

See [Documentation/ROADMAP.md](Documentation/ROADMAP.md) for the implementation order.
