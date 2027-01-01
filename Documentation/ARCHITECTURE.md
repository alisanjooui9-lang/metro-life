# Architecture

## High-level components

1. Unity Android client — rendering, input, UI, local presentation, and sending player intent.
2. Supabase Auth — account identity and session issuance.
3. PostgreSQL — persistent profiles, wallets, ledger entries, reports, and moderation records.
4. Trusted backend — validates sensitive actions and coordinates database operations.
5. Dedicated game server — authoritative multiplayer simulation and player synchronization.
6. Admin dashboard — staff-only moderation and operational tools.

## Trust boundaries

The Unity client is untrusted. Never accept client-submitted wallet balances, ban decisions, job rewards, or authoritative movement state as truth.

The Supabase service-role key belongs only in trusted server environments. Never embed it in Unity, public web code, or the repository.

## Realtime separation

Chat presence and notifications may use a managed realtime service. Real-time gameplay movement should use a game networking transport and a server that validates player state. A database realtime feed alone is not a complete multiplayer game server.

## First playable milestone

- A player can create an account and sign in.
- A player profile is created.
- The Unity client can enter a small test scene.
- Two authenticated clients can connect to a test server and see each other.
- Disconnecting and reconnecting does not corrupt profile data.

## Pending decisions

- Unity editor version and render pipeline package version
- Multiplayer networking stack and hosting provider
- Server region and expected concurrent player count
- Initial city scope and Android performance target
