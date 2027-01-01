# METRO LIFE — Connected gameplay architecture

## Shared identity
Every gameplay record is linked to the authenticated Supabase user UUID. The Unity bootstrap is the composition root: authentication creates one player-data service and one chat service. New gameplay screens must receive services from this bootstrap; they must not create their own auth clients or keep independent player IDs.

## Feature graph
- Profile / identity: `profiles.id` is the owner key for all player systems.
- Wallet: `player_wallets` and `wallet_transactions` remain server-write-only.
- Jobs: `job_definitions` is the active catalogue; `player_jobs` is the player's current job and progression.
- Garage: `vehicle_catalog` is the catalogue; `player_vehicles` is the player's owned fleet.
- Smartphone: contacts and messages are scoped to the authenticated sender/recipient. The phone is a UI over existing server records, not a separate account system.
- Properties: each property belongs to the same profile.
- Presence: online status is published by the trusted session/game server.
- Chat and reports: remain attached to the same profile identity.

## Trust boundaries
Unity is an untrusted client. It may read rows allowed by RLS and request actions from a trusted backend. It must never directly set wallet balances, purchase vehicles, grant jobs/rewards, change vehicle condition/fuel, mark messages read, set presence, or moderate players. These actions require authenticated server endpoints with ownership checks, validation, rate limits, idempotency keys and audit records. Do not ship a Supabase service-role key in the app.

## Database setup
Apply in order:
1. `Database/migrations/001_initial_schema.sql`
2. `Database/migrations/002_chat_foundation.sql`
3. `Database/migrations/003_city_gameplay.sql`

The third migration creates the connected data model and read policies. It does not deploy a game server or make gameplay actions live by itself.

## Unity scene wiring
Use one persistent `MetroLifeAuthBootstrap` in the first scene. Assign the same Auth Config asset used by the login panel. All scene-level controllers should obtain `PlayerData` and `Chat` from this bootstrap. Keep one player identity across the phone, garage, job board, profile and chat. UI references (TMP labels, buttons, vehicle prefabs, character rig, cameras) are assigned in Unity Inspector; source files alone cannot create or validate scene objects.

## Production milestones
1. Configure Supabase and apply migrations; verify signup creates profile and wallet.
2. Build and compile the Unity Android project; wire login and player profile screens.
3. Implement the authoritative backend API and multiplayer server.
4. Connect job board, garage, phone and economy screens to that API.
5. Add vehicle/character assets, touch controls, city scenes, audio and performance profiles.
6. Test two real clients, reconnect, abuse limits, RLS and Android devices before release.
