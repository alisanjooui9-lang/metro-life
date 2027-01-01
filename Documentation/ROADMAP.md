# METRO LIFE Development Roadmap

## Phase 0 — Repository foundation
- [x] Initialize repository documentation
- [x] Define technology direction and security principles
- [ ] Create Unity project (URP, Android target)
- [ ] Add Unity project settings and packages

## Phase 1 — Accounts and player data
- [ ] Configure Supabase project
- [ ] Apply database migrations
- [x] Commit email sign-up/sign-in client code (live integration test pending)
- [x] Commit Google OAuth PKCE client code (provider configuration and device test pending)
- [x] Add player profile and wallet read services
- [x] Add password recovery email request (reset callback flow pending)
- [x] Add in-process session refresh checks (secure persistent storage pending)

## Phase 2 — Playable offline prototype
- [ ] Third-person character controller
- [ ] Touch controls for Android
- [ ] Camera follow
- [ ] Basic clay-style placeholder character with final-model-compatible rig
- [ ] Character profile and customization data model
- [x] Connected database model for jobs, owned vehicles, phone contacts/messages, properties, and player presence (migration committed; backend wiring pending)
- [ ] Small test environment and first city block
- [ ] Skippable cinematic intro and main-menu shell

## Phase 3 — Online foundation
- [ ] Select and implement dedicated authoritative game server
- [ ] Authenticate game connections
- [ ] Synchronize player movement and presence
- [ ] Reconnect and disconnect handling
- [ ] Server capacity and abuse limits

## Phase 4 — Social systems
- [x] Public chat REST schema and Unity polling panel (push Realtime pending)
- [ ] Private messages
- [ ] Player block and report
- [x] Player and chat-message report submission
- [ ] Moderation queue and server-side rate limits

## Phase 5 — City gameplay
- [ ] First compact city district with selected interiors
- [ ] Original high-quality car and motorcycle asset pipeline
- [ ] Vehicle ownership, driving, garage, repair, and customization (database read model committed; gameplay API and Unity UI pending)
- [ ] Job framework with server-validated tasks and rewards (job catalogue/player-job schema committed)
- [ ] First complete job loop (taxi or delivery)
- [ ] Server-authoritative COIN and GEM economy
- [ ] In-game smartphone shell and map/navigation app (contacts/messages data model committed)
- [ ] Contacts, private messages, bank, marketplace, and job apps

## Phase 6 — Administration and release
- [ ] Admin roles and protected dashboard
- [ ] Ban/unban with reason and audit history
- [ ] Monitoring and backups
- [ ] Original audio, ambient city sound, and vehicle feedback
- [ ] Android Low/Medium/High graphics profiles and device profiling
- [ ] Accessibility, safe-area, and reduced-motion checks
- [ ] Closed testing and release preparation

## Implementation order

Do not build all features at once. First prove the account flow, then a playable offline prototype, then a small online test with two clients. Add economy and moderation only after server authority and permissions are in place.


## Expanded game specification

See [GAMEPLAY_SPEC.md](GAMEPLAY_SPEC.md) for the full character, job, vehicle, smartphone, city, economy, multiplayer, moderation, cinematic, audio, and Android quality requirements.
