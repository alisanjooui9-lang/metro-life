# METRO LIFE

**Your Life. Your City. Your Story.**

METRO LIFE is an Android online multiplayer city role-play game built with **Unity and C#**.

## Project status

The Unity project scaffold and an offline generated city-block prototype source are now committed. Unity Editor compilation and Android build have not yet been run. Supabase has not been configured for this repository, and no multiplayer game server has been deployed. Do not treat the current source as a tested release.

## First release scope

- Email registration and login
- Google sign-in
- Customizable player profiles and clay-style prototype characters
- Original compact city districts with selected interiors
- Multiplayer sessions and player synchronization
- Public/private chat, player reports, and moderation
- Original detailed cars and motorcycles, driving, garage, and customization
- Occupations and server-validated job missions for every character
- In-game smartphone with map, contacts, messages, bank, marketplace, and job apps
- Server-authoritative COIN and GEM economy
- Web administration panel with ban/unban and audit history
- Cinematic entry, original audio, and scalable Android graphics

## Technology direction

- Game client: Unity (3D, URP, C#)
- Identity and database: Supabase Auth + PostgreSQL
- Realtime chat: managed realtime service or dedicated chat API
- Gameplay networking: dedicated authoritative game server
- Admin: web dashboard backed by protected server APIs

## Repository layout

- `Unity/` — Unity client source and project documentation
- `Backend/` — trusted server-side API and services
- `Database/` — database migrations and policies
- `Admin-Panel/` — moderation dashboard
- `Documentation/` — architecture, setup guides, and milestones

## Current implementation

- Supabase email sign-up and sign-in REST client
- Google OAuth PKCE flow with mobile deep-link callback handling
- Basic Unity login/register UI controller
- Authenticated player profile and wallet read service
- Player report submission
- Authenticated read service for active jobs, vehicle catalogue, player-owned vehicles, and phone inbox (requires configured Supabase + applied migrations)
- Migration 004 seeds a starter vehicle catalogue and initializes job/presence rows for profiles
- Global chat REST service and Unity polling panel
- Offline 3D city-block vertical-slice source with third-person movement, a prototype sedan, touch HUD, phone tabs, and local demo job loop (Unity compile/device test pending)
- Initial PostgreSQL schema and RLS policies
- Automatic refresh checks while the app process is running

## Known limitations before production

- Unity Editor compilation and Android build are still pending; follow Documentation/PROTOTYPE_BUILD.md.
- Supabase project URL, publishable key, email provider, Google provider, and redirect URLs must be configured.
- Access/refresh tokens and the PKCE verifier are currently held in memory; secure Android Keystore storage and app-restart session restoration are not implemented.
- Password recovery email is requested, but the in-app password-reset callback and new-password screen are not implemented.
- Auth, player-data, chat, and city-data flows have not yet been integration-tested against a live Supabase project.
- The new city-data client is read-only; there is no trusted gameplay API for job hiring/completion, purchases, private-message sending, or live player movement.
- Push-based Realtime chat, authoritative private-message sending, job progression, vehicle purchases/driving, economy mutations, and admin backend are not implemented yet. Migration 003 provides protected read models, not a live game server.

## Security principles

- Never put service-role keys, private API keys, or server secrets in the Unity client.
- The client must not decide wallet balances, ban status, or authoritative player state.
- All economy changes must be validated by trusted server code and recorded.
- Moderation actions must be permission-checked and audited.
- Chat should support reporting, blocking, and moderation.

## Setup

Start with [Documentation/AUTH_SETUP.md](Documentation/AUTH_SETUP.md), then apply migrations 001–004 in order and follow [Documentation/CITY_DATA_CONNECTION.md](Documentation/CITY_DATA_CONNECTION.md). Then review [Documentation/ARCHITECTURE.md](Documentation/ARCHITECTURE.md), [Documentation/GAMEPLAY_SPEC.md](Documentation/GAMEPLAY_SPEC.md), [Documentation/CONNECTED_GAMEPLAY.md](Documentation/CONNECTED_GAMEPLAY.md), and [Documentation/ROADMAP.md](Documentation/ROADMAP.md).
