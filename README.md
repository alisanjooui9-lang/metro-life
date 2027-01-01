# METRO LIFE

**Your Life. Your City. Your Story.**

METRO LIFE is an Android online multiplayer city role-play game built with **Unity and C#**.

## Project status

The GitHub foundation and first Unity authentication/player-data source files are committed. The Unity project has not yet been generated or compiled, Supabase has not been configured for this repository, and no multiplayer game server has been deployed. Do not treat the current source as a tested release.

## First release scope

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
- Global chat REST service and Unity polling panel
- Initial PostgreSQL schema and RLS policies
- Automatic refresh checks while the app process is running

## Known limitations before production

- Unity Editor project creation and compilation are still pending.
- Supabase project URL, publishable key, email provider, Google provider, and redirect URLs must be configured.
- Access/refresh tokens and the PKCE verifier are currently held in memory; secure Android Keystore storage and app-restart session restoration are not implemented.
- Password recovery email is requested, but the in-app password-reset callback and new-password screen are not implemented.
- Auth, player-data, and chat flows have not yet been integration-tested against a live Supabase project.
- Push-based Realtime chat, private messages, chat rate limiting, vehicle gameplay, jobs, economy mutations, and admin backend are not implemented yet.

## Security principles

- Never put service-role keys, private API keys, or server secrets in the Unity client.
- The client must not decide wallet balances, ban status, or authoritative player state.
- All economy changes must be validated by trusted server code and recorded.
- Moderation actions must be permission-checked and audited.
- Chat should support reporting, blocking, and moderation.

## Setup

Start with [Documentation/AUTH_SETUP.md](Documentation/AUTH_SETUP.md), then review [Documentation/ARCHITECTURE.md](Documentation/ARCHITECTURE.md) and [Documentation/ROADMAP.md](Documentation/ROADMAP.md).
